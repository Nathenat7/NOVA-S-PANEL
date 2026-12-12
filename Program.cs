using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using NAudio.CoreAudioApi;
using LibreHardwareMonitor.Hardware;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Sécurisation téléphone : si un code PIN est activé depuis le PC,
// les actions sensibles (POST /api/...) exigent un appareil déverrouillé.
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";
    var isSensitivePost =
        HttpMethods.IsPost(context.Request.Method) &&
        path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) &&
        !path.Equals("/api/security/login", StringComparison.OrdinalIgnoreCase) &&
        !path.Equals("/api/security/pin", StringComparison.OrdinalIgnoreCase) &&
        !path.Equals("/api/pairing/claim", StringComparison.OrdinalIgnoreCase);

    if (isSensitivePost && PanelSecurity.PinEnabled && !PanelSecurity.IsAuthenticated(context) &&
        !PanelPairing.IsPaired(context))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new
        {
            success = false,
            pinRequired = true,
            message = "Code PIN requis pour contrôler le panneau depuis cet appareil."
        });
        return;
    }

    await next();
});

app.MapGet("/api/security/status", (HttpContext context) => Results.Ok(new
{
    success = true,
    pinEnabled = PanelSecurity.PinEnabled,
    authenticated = PanelSecurity.IsAuthenticated(context)
}));

app.MapPost("/api/security/login", (HttpContext context, PinRequest? request) =>
{
    if (!PanelSecurity.PinEnabled)
        return Results.Ok(new { success = true, message = "Aucun code PIN activé." });

    if (!PanelSecurity.TryLogin(context, request?.Pin, out var message))
        return Results.Json(new { success = false, message }, statusCode: StatusCodes.Status401Unauthorized);

    return Results.Ok(new { success = true, message });
});

// Le PIN ne peut être défini ou désactivé que depuis le PC lui-même (localhost).
app.MapPost("/api/security/pin", (HttpContext context, PinRequest? request) =>
{
    var remote = context.Connection.RemoteIpAddress;
    if (remote is null || !IPAddress.IsLoopback(remote))
        return Results.Json(new
        {
            success = false,
            message = "Le code PIN ne peut être modifié que depuis le PC, sur localhost."
        }, statusCode: StatusCodes.Status403Forbidden);

    if (!PanelSecurity.TrySetPin(request?.Pin, out var message))
        return Results.BadRequest(new { success = false, message });

    return Results.Ok(new { success = true, message });
});

// Appairage téléphone <-> PC : code temporaire généré sur le PC (localhost),
// saisi sur le téléphone, appareil ensuite reconnu 90 jours et révocable.
app.MapPost("/api/pairing/code", (HttpContext context) =>
{
    var remote = context.Connection.RemoteIpAddress;
    if (remote is null || !IPAddress.IsLoopback(remote))
        return Results.Json(new { success = false, message = "Le code d'appairage ne peut être généré que depuis le PC." },
            statusCode: StatusCodes.Status403Forbidden);
    var (code, expires) = PanelPairing.CreateCode();
    var port = context.Connection.LocalPort;
    var urls = NetworkInterface.GetAllNetworkInterfaces()
        .Where(nic => nic.OperationalStatus == OperationalStatus.Up &&
                      nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
        .SelectMany(nic => nic.GetIPProperties().UnicastAddresses)
        .Where(address => address.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        .Select(address => $"http://{address.Address}:{port}/widgets?pair={code}")
        .Distinct()
        .ToList();
    return Results.Ok(new { success = true, code, expiresAt = expires, urls });
});

app.MapPost("/api/pairing/claim", (HttpContext context, PairingClaimRequest? request) =>
{
    if (!PanelPairing.TryClaim(context, request?.Code, request?.Name, out var message))
        return Results.Json(new { success = false, message }, statusCode: StatusCodes.Status401Unauthorized);
    return Results.Ok(new { success = true, message });
});

app.MapGet("/api/pairing/status", (HttpContext context) => Results.Ok(new
{
    success = true,
    paired = PanelPairing.IsPaired(context),
    deviceName = PanelPairing.DeviceName(context)
}));

app.MapGet("/api/pairing/devices", (HttpContext context) =>
{
    var remote = context.Connection.RemoteIpAddress;
    if (remote is null || !IPAddress.IsLoopback(remote))
        return Results.Json(new { success = false, message = "Liste réservée au PC." },
            statusCode: StatusCodes.Status403Forbidden);
    return Results.Ok(new { success = true, devices = PanelPairing.ListDevices() });
});

app.MapPost("/api/pairing/revoke", (HttpContext context, PairingRevokeRequest? request) =>
{
    var remote = context.Connection.RemoteIpAddress;
    if (remote is null || !IPAddress.IsLoopback(remote))
        return Results.Json(new { success = false, message = "Révocation réservée au PC." },
            statusCode: StatusCodes.Status403Forbidden);
    var removed = PanelPairing.Revoke(request?.Id);
    return Results.Ok(new { success = removed, message = removed ? "Appareil révoqué." : "Appareil introuvable." });
});

// NOVA'S PANEL — API et pages
app.MapGet("/", () => Results.Content(Dashboard.Home, "text/html; charset=utf-8"));
app.MapGet("/commands", () => Results.Content(Dashboard.Commands, "text/html; charset=utf-8"));
app.MapGet("/audio", () => Results.Content(Dashboard.Audio, "text/html; charset=utf-8"));

app.MapGet("/widgets", () => Results.Content(DashboardWidgets.Page, "text/html; charset=utf-8"));

static IResult ServeNovaAsset(string fileName)
{
    string[] candidates =
    {
        Path.Combine(Directory.GetCurrentDirectory(), fileName),
        Path.Combine(AppContext.BaseDirectory, fileName)
    };
    foreach (string candidate in candidates)
    {
        if (File.Exists(candidate))
            return Results.File(File.ReadAllBytes(candidate), "image/webp");
    }
    return Results.NotFound();
}

app.MapGet("/assets/nova-logo.webp", () => ServeNovaAsset("nova-logo.webp"));
app.MapGet("/assets/nova-robot.webp", () => ServeNovaAsset("nova-robot.webp"));

// Widget « Ouvrir une application » : chemin .exe/.lnk validé côté serveur,
// aucun argument, aucune commande arbitraire.
app.MapPost("/api/widgets/open-app", (OpenAppRequest? request) =>
{
    if (!PcActions.TryOpenApp(request?.Path, out var message))
        return Results.BadRequest(new { success = false, message });

    return Results.Ok(new { success = true, message });
});

// Logo du widget app : vraie icône extraite du fichier .exe/.lnk du jeu ou de l'app.
app.MapGet("/api/widgets/app-icon", (string? path) =>
{
    if (!PcActions.TryValidateAppPath(path, out var candidate, out _))
        return Results.NotFound();

    try
    {
        using var icon = Icon.ExtractAssociatedIcon(candidate);
        if (icon is null)
            return Results.NotFound();

        using var bitmap = icon.ToBitmap();
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return Results.File(stream.ToArray(), "image/png");
    }
    catch
    {
        return Results.NotFound();
    }
});

// Jeux Steam installés sur le PC, détectés dans la bibliothèque Steam.
app.MapGet("/api/steam/games", () =>
{
    var games = SteamLibrary.GetInstalledGames();
    return Results.Ok(new
    {
        success = true,
        steamFound = SteamLibrary.SteamPath is not null,
        games = games.Select(g => new { appId = g.AppId, name = g.Name })
    });
});

app.MapPost("/api/widgets/open-steam", (OpenSteamRequest? request) =>
{
    if (request is null || request.AppId <= 0)
        return Results.BadRequest(new { success = false, message = "Jeu Steam invalide." });

    var game = SteamLibrary.GetInstalledGames().FirstOrDefault(g => g.AppId == request.AppId);
    if (game is null)
        return Results.BadRequest(new
        {
            success = false,
            message = "Ce jeu n'est pas détecté dans la bibliothèque Steam du PC."
        });

    try
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "steam://rungameid/" + game.AppId,
            UseShellExecute = true
        });
        return Results.Ok(new { success = true, message = game.Name + " lancé via Steam." });
    }
    catch (Exception ex)
    {
        return Results.Problem(title: "Lancement Steam impossible", detail: ex.Message);
    }
});

// Logo du jeu Steam : icône extraite de l'exécutable principal du jeu.
app.MapGet("/api/widgets/steam-icon", (int appId) =>
{
    var game = SteamLibrary.GetInstalledGames().FirstOrDefault(g => g.AppId == appId);
    var exe = game is null ? null : SteamLibrary.FindGameExecutable(game);
    if (exe is null)
        return Results.NotFound();

    try
    {
        using var icon = Icon.ExtractAssociatedIcon(exe);
        if (icon is null)
            return Results.NotFound();

        using var bitmap = icon.ToBitmap();
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return Results.File(stream.ToArray(), "image/png");
    }
    catch
    {
        return Results.NotFound();
    }
});

app.MapGet("/api/monitor", () =>
{
    try
    {
        var cpu = MonitorData.GetCpu();
        var ram = MonitorData.GetRam();
        var gpu = MonitorData.GetGpu();
        var network = MonitorData.GetNetwork();

        return Results.Ok(new
        {
            cpu = new { percent = cpu },
            ramUsed = ram.Used,
            ramTotal = ram.Total,
            ramPercent = ram.Total > 0 ? Math.Round(ram.Used * 100d / ram.Total, 1) : 0,
            gpuLoad = gpu.Load,
            gpuTemperature = gpu.Temperature,
            gpuName = gpu.Name,
            download = network.Download,
            upload = network.Upload,
            diskFreeGB = GetDiskFreeGB(),
            diskTotalGB = GetDiskTotalGB(),
            uptimeSeconds = Environment.TickCount64 / 1000
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(title: "Erreur de surveillance", detail: ex.Message);
    }
});

static double GetDiskFreeGB()
{
    try
    {
        var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\");
        return Math.Round(drive.AvailableFreeSpace / 1024d / 1024d / 1024d, 1);
    }
    catch { return 0; }
}

static double GetDiskTotalGB()
{
    try
    {
        var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\");
        return Math.Round(drive.TotalSize / 1024d / 1024d / 1024d, 1);
    }
    catch { return 0; }
}

app.MapGet("/api/status", () => Results.Ok(new
{
    application = "NOVA'S PANEL",
    version = "0.12.0",
    status = "online",
    computer = Environment.MachineName,
    system = RuntimeInformation.OSDescription,
    processors = Environment.ProcessorCount,
    panelMemoryMB = Math.Round(Environment.WorkingSet / 1024d / 1024d, 1),
    time = DateTime.Now
}));

app.MapPost("/api/action", (ActionRequest? request) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Action))
        return Results.BadRequest(new { success = false, message = "Commande invalide." });

    try
    {
        switch (request.Action.Trim().ToLowerInvariant())
        {
            case "explorer":
                PcActions.Start("explorer.exe");
                break;
            case "notepad":
                PcActions.Start("notepad.exe");
                break;
            case "calculator":
                PcActions.Start("calc.exe");
                break;
            case "taskmanager":
                PcActions.Start("taskmgr.exe");
                break;
            case "settings":
                PcActions.Start("ms-settings:");
                break;
            case "steam":
                PcActions.Start("steam://open/main");
                break;
            case "discord":
                PcActions.Start("discord://");
                break;
            case "lock":
                if (!PcActions.Lock())
                    return Results.Problem(
                        title: "Verrouillage impossible",
                        detail: "Windows n'a pas pu verrouiller la session.");
                break;
            default:
                return Results.BadRequest(new
                {
                    success = false,
                    message = "Commande inconnue ou non autorisée."
                });
        }

        return Results.Ok(new { success = true, message = "Commande envoyée au PC." });
    }
    catch (Exception ex)
    {
        return Results.Problem(title: "Erreur de commande", detail: ex.Message);
    }
});

// Audio : périphériques Windows par défaut
app.MapGet("/api/audio", AudioControl.Get);
app.MapGet("/api/audio/devices", AudioControl.GetDevices);
app.MapPost("/api/audio/device", AudioControl.SetDefaultDevice);
app.MapPost("/api/audio/output/volume", AudioControl.SetOutputVolume);
app.MapPost("/api/audio/output/mute", AudioControl.SetOutputMute);
app.MapPost("/api/audio/microphone/volume", AudioControl.SetMicrophoneVolume);
app.MapPost("/api/audio/microphone/mute", AudioControl.SetMicrophoneMute);

// Vraie application Windows indépendante : fenêtre propre, sans navigateur.
using var singleInstance = new Mutex(true, "NOVAS-PANEL-SINGLE-INSTANCE", out var isFirstInstance);
if (!isFirstInstance)
{
    return;
}

var serverTask = Task.Run(() =>
{
    try
    {
        app.Run("http://0.0.0.0:5073");
    }
    catch (IOException)
    {
        // Port déjà pris : la fenêtre affichera le panneau existant.
    }
});

ApplicationConfiguration.Initialize();
Application.Run(new NovaPanelForm());
await serverTask;

public sealed class NovaPanelForm : Form
{
    private readonly WebView2 _webView = new() { Dock = DockStyle.Fill };
    private readonly NotifyIcon _trayIcon = new();
    private bool _reallyClose;

    public NovaPanelForm()
    {
        Text = "NOVA'S PANEL";
        Width = 1280;
        Height = 860;
        MinimumSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(8, 9, 16);

        var iconPath = Path.Combine(AppContext.BaseDirectory, "nova-logo.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
            _trayIcon.Icon = new Icon(iconPath);
        }
        else
        {
            _trayIcon.Icon = SystemIcons.Application;
        }

        Controls.Add(_webView);
        Load += async (_, _) => await InitializeWebViewAsync();

        _trayIcon.Text = "NOVA'S PANEL";
        _trayIcon.Visible = true;
        var menu = new ContextMenuStrip();
        menu.Items.Add("Ouvrir NOVA'S PANEL", null, (_, _) => ShowPanel());
        menu.Items.Add("Quitter", null, (_, _) =>
        {
            _reallyClose = true;
            _trayIcon.Visible = false;
            Close();
        });
        _trayIcon.ContextMenuStrip = menu;
        _trayIcon.DoubleClick += (_, _) => ShowPanel();
    }

    private async Task InitializeWebViewAsync()
    {
        await _webView.EnsureCoreWebView2Async();
        _webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
        _webView.CoreWebView2.Settings.IsStatusBarEnabled = false;

        for (var attempt = 0; attempt < 40; attempt++)
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
                var response = await client.GetAsync("http://localhost:5073/api/status");
                if (response.IsSuccessStatusCode) break;
            }
            catch
            {
                await Task.Delay(250);
            }
        }

        _webView.Source = new Uri("http://localhost:5073/widgets");
    }

    private void ShowPanel()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_reallyClose)
        {
            e.Cancel = true;
            Hide();
            _trayIcon.ShowBalloonTip(2500, "NOVA'S PANEL",
                "Le panneau continue de tourner ici. Double-clique pour le rouvrir, clic droit pour quitter.",
                ToolTipIcon.Info);
            return;
        }

        base.OnFormClosing(e);
    }
}

public sealed class ActionRequest
{
    public string Action { get; set; } = "";
}

public sealed class OpenAppRequest
{
    public string Path { get; set; } = "";
}

public sealed class OpenSteamRequest
{
    public int AppId { get; set; }
}

public sealed class PinRequest
{
    public string Pin { get; set; } = "";
}

public sealed class PairingClaimRequest
{
    public string? Code { get; set; }
    public string? Name { get; set; }
}

public sealed class PairingRevokeRequest
{
    public string? Id { get; set; }
}

public static class PanelPairing
{
    private static readonly object Lock = new();
    private static string? _pendingCode;
    private static DateTime _pendingExpires;
    private static readonly Dictionary<string, (int Attempts, DateTime WindowStart)> ClaimAttempts = new();
    private static List<PairedDevice>? _devices;

    private sealed class PairedDevice
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string TokenHash { get; set; } = "";
        public DateTime PairedAt { get; set; }
        public DateTime LastSeen { get; set; }
    }

    private static string FilePath =>
        Path.Combine(AppContext.BaseDirectory, "novas-panel-pairing.json");

    private static List<PairedDevice> Devices
    {
        get
        {
            if (_devices is not null) return _devices;
            try
            {
                _devices = File.Exists(FilePath)
                    ? System.Text.Json.JsonSerializer.Deserialize<List<PairedDevice>>(File.ReadAllText(FilePath)) ?? new()
                    : new();
            }
            catch { _devices = new(); }
            return _devices;
        }
    }

    private static void Save()
    {
        try
        {
            File.WriteAllText(FilePath, System.Text.Json.JsonSerializer.Serialize(Devices));
        }
        catch { }
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public static (string Code, DateTime ExpiresAt) CreateCode()
    {
        lock (Lock)
        {
            _pendingCode = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            _pendingExpires = DateTime.UtcNow.AddMinutes(5);
            return (_pendingCode, _pendingExpires);
        }
    }

    public static bool TryClaim(HttpContext context, string? code, string? name, out string message)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "inconnu";
        lock (Lock)
        {
            var now = DateTime.UtcNow;
            if (ClaimAttempts.TryGetValue(ip, out var entry) &&
                now - entry.WindowStart < TimeSpan.FromMinutes(1) && entry.Attempts >= 5)
            {
                message = "Trop de tentatives. Réessaie dans une minute.";
                return false;
            }

            var clean = (code ?? "").Trim();
            if (_pendingCode is null || now > _pendingExpires ||
                !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(clean.PadRight(6)),
                    Encoding.UTF8.GetBytes(_pendingCode)))
            {
                var attempts = ClaimAttempts.TryGetValue(ip, out var current) &&
                               now - current.WindowStart < TimeSpan.FromMinutes(1)
                    ? current.Attempts + 1 : 1;
                ClaimAttempts[ip] = (attempts, attempts == 1 ? now : ClaimAttempts[ip].WindowStart);
                message = "Code d'appairage incorrect ou expiré. Génère-en un nouveau sur le PC.";
                return false;
            }

            ClaimAttempts.Remove(ip);
            _pendingCode = null;
            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var device = new PairedDevice
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = string.IsNullOrWhiteSpace(name) ? "Téléphone" : name.Trim()[..Math.Min(40, name.Trim().Length)],
                TokenHash = Hash(token),
                PairedAt = now,
                LastSeen = now
            };
            Devices.Add(device);
            Save();
            context.Response.Cookies.Append("novas_paired", token, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(90),
                Path = "/"
            });
            message = "Appareil appairé : " + device.Name + ". Bienvenue dans le panel !";
            return true;
        }
    }

    private static PairedDevice? Find(HttpContext context)
    {
        var token = context.Request.Cookies["novas_paired"];
        if (string.IsNullOrEmpty(token)) return null;
        lock (Lock)
        {
            var hash = Hash(token);
            var device = Devices.FirstOrDefault(d =>
                CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(d.TokenHash), Encoding.UTF8.GetBytes(hash)));
            if (device is not null)
            {
                device.LastSeen = DateTime.UtcNow;
                Save();
            }
            return device;
        }
    }

    public static bool IsPaired(HttpContext context) => Find(context) is not null;

    public static string? DeviceName(HttpContext context) => Find(context)?.Name;

    public static object ListDevices()
    {
        lock (Lock)
        {
            return Devices.Select(d => new
            {
                id = d.Id,
                name = d.Name,
                pairedAt = d.PairedAt,
                lastSeen = d.LastSeen
            }).ToList();
        }
    }

    public static bool Revoke(string? id)
    {
        lock (Lock)
        {
            var removed = Devices.RemoveAll(d => d.Id == id) > 0;
            if (removed) Save();
            return removed;
        }
    }
}

public static class PanelSecurity
{
    private static readonly object Lock = new();
    private static readonly HashSet<string> Sessions = new();
    private static readonly Dictionary<string, (int Attempts, DateTime WindowStart)> LoginAttempts = new();
    private static string? _salt;
    private static string? _hash;
    private static bool _loaded;

    private static string FilePath =>
        Path.Combine(AppContext.BaseDirectory, "novas-panel-security.json");

    public static bool PinEnabled
    {
        get
        {
            EnsureLoaded();
            return !string.IsNullOrEmpty(_hash);
        }
    }

    private static void EnsureLoaded()
    {
        lock (Lock)
        {
            if (_loaded) return;
            _loaded = true;
            try
            {
                if (!File.Exists(FilePath)) return;
                var json = File.ReadAllText(FilePath);
                using var document = System.Text.Json.JsonDocument.Parse(json);
                _salt = document.RootElement.GetProperty("salt").GetString();
                _hash = document.RootElement.GetProperty("hash").GetString();
            }
            catch
            {
                _salt = null;
                _hash = null;
            }
        }
    }

    private static string ComputeHash(string salt, string pin)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + pin));
        return Convert.ToHexString(bytes);
    }

    public static bool TrySetPin(string? pin, out string message)
    {
        EnsureLoaded();
        pin = (pin ?? "").Trim();
        lock (Lock)
        {
            if (pin.Length == 0)
            {
                _salt = null;
                _hash = null;
                Sessions.Clear();
                try { if (File.Exists(FilePath)) File.Delete(FilePath); } catch { }
                message = "Code PIN désactivé.";
                return true;
            }

            if (pin.Length < 4 || pin.Length > 8 || !pin.All(char.IsDigit))
            {
                message = "Le code PIN doit contenir 4 à 8 chiffres.";
                return false;
            }

            _salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            _hash = ComputeHash(_salt, pin);
            Sessions.Clear();
            try
            {
                File.WriteAllText(FilePath,
                    "{\"salt\":\"" + _salt + "\",\"hash\":\"" + _hash + "\"}");
            }
            catch (Exception ex)
            {
                message = "PIN activé pour cette session, mais sauvegarde impossible : " + ex.Message;
                return true;
            }
            message = "Code PIN activé. Les téléphones devront le saisir pour contrôler le PC.";
            return true;
        }
    }

    public static bool IsAuthenticated(HttpContext context)
    {
        if (!PinEnabled) return true;
        var token = context.Request.Cookies["novas_session"];
        if (string.IsNullOrEmpty(token)) return false;
        lock (Lock)
        {
            return Sessions.Contains(token);
        }
    }

    public static bool TryLogin(HttpContext context, string? pin, out string message)
    {
        EnsureLoaded();
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "inconnu";
        lock (Lock)
        {
            var now = DateTime.UtcNow;
            if (LoginAttempts.TryGetValue(ip, out var entry) &&
                now - entry.WindowStart < TimeSpan.FromMinutes(1) &&
                entry.Attempts >= 5)
            {
                message = "Trop de tentatives. Réessaie dans une minute.";
                return false;
            }

            var candidate = ComputeHash(_salt ?? "", (pin ?? "").Trim());
            var ok = _hash is not null &&
                     CryptographicOperations.FixedTimeEquals(
                         Encoding.UTF8.GetBytes(candidate),
                         Encoding.UTF8.GetBytes(_hash));

            if (!ok)
            {
                var attempts = LoginAttempts.TryGetValue(ip, out var current) &&
                               now - current.WindowStart < TimeSpan.FromMinutes(1)
                    ? current.Attempts + 1
                    : 1;
                LoginAttempts[ip] = (attempts,
                    attempts == 1 ? now : LoginAttempts[ip].WindowStart);
                message = "Code PIN incorrect.";
                return false;
            }

            LoginAttempts.Remove(ip);
            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            Sessions.Add(token);
            context.Response.Cookies.Append("novas_session", token, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                Path = "/"
            });
            message = "Appareil déverrouillé.";
            return true;
        }
    }
}

public sealed record SteamGame(int AppId, string Name, string LibraryPath, string InstallDir);

public static class SteamLibrary
{
    private static readonly string[] NonGameNames =
    {
        "Steamworks Common Redistributables",
        "Proton",
        "Steam Linux Runtime",
        "SteamVR"
    };

    public static string? SteamPath => FindSteamPath();

    private static string? FindSteamPath()
    {
        var fromRegistry = ReadSteamPathFromRegistry();
        if (!string.IsNullOrWhiteSpace(fromRegistry) && Directory.Exists(fromRegistry))
            return fromRegistry.Replace('/', '\\');

        string[] candidates =
        {
            @"C:\Program Files (x86)\Steam",
            @"C:\Program Files\Steam",
            @"D:\Steam",
            @"E:\Steam"
        };
        return candidates.FirstOrDefault(Directory.Exists);
    }

    private static string? ReadSteamPathFromRegistry()
    {
        const int HKEY_CURRENT_USER = unchecked((int)0x80000001);
        const int KEY_READ = 0x20019;
        IntPtr key = IntPtr.Zero;
        try
        {
            if (RegOpenKeyEx(HKEY_CURRENT_USER, @"Software\Valve\Steam", 0, KEY_READ, out key) != 0)
                return null;

            var buffer = new StringBuilder(512);
            var size = buffer.Capacity * 2;
            if (RegQueryValueEx(key, "SteamPath", IntPtr.Zero, out _, buffer, ref size) != 0)
                return null;

            return buffer.ToString();
        }
        catch
        {
            return null;
        }
        finally
        {
            if (key != IntPtr.Zero)
                RegCloseKey(key);
        }
    }

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegOpenKeyEx(int hKey, string subKey, int options, int access, out IntPtr result);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegQueryValueEx(IntPtr hKey, string valueName, IntPtr reserved, out int type, StringBuilder data, ref int size);

    [DllImport("advapi32.dll")]
    private static extern int RegCloseKey(IntPtr hKey);

    private static List<string> GetLibraryPaths()
    {
        var libraries = new List<string>();
        var steam = SteamPath;
        if (steam is null)
            return libraries;

        libraries.Add(steam);
        var vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
        try
        {
            if (File.Exists(vdf))
            {
                var text = File.ReadAllText(vdf);
                foreach (Match match in Regex.Matches(text, "\"path\"\\s+\"([^\"]+)\""))
                {
                    var path = match.Groups[1].Value.Replace(@"\\", @"\");
                    if (Directory.Exists(path) &&
                        !libraries.Contains(path, StringComparer.OrdinalIgnoreCase))
                        libraries.Add(path);
                }
            }
        }
        catch
        {
            // Bibliothèque principale seule si le fichier est illisible.
        }
        return libraries;
    }

    public static List<SteamGame> GetInstalledGames()
    {
        var games = new Dictionary<int, SteamGame>();
        foreach (var library in GetLibraryPaths())
        {
            var steamapps = Path.Combine(library, "steamapps");
            if (!Directory.Exists(steamapps))
                continue;

            string[] manifests;
            try
            {
                manifests = Directory.GetFiles(steamapps, "appmanifest_*.acf");
            }
            catch
            {
                continue;
            }

            foreach (var manifest in manifests)
            {
                try
                {
                    var text = File.ReadAllText(manifest);
                    var appIdText = ReadAcfValue(text, "appid");
                    var name = ReadAcfValue(text, "name");
                    var installDir = ReadAcfValue(text, "installdir");
                    if (!int.TryParse(appIdText, out var appId) ||
                        string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(installDir))
                        continue;
                    if (NonGameNames.Any(n => name.Contains(n, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    games[appId] = new SteamGame(appId, name, library, installDir);
                }
                catch
                {
                    // Manifeste illisible : on passe au suivant.
                }
            }
        }
        return games.Values.OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static string? ReadAcfValue(string text, string key)
    {
        var match = Regex.Match(text, "\"" + Regex.Escape(key) + "\"\\s+\"([^\"]*)\"",
            RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }

    public static string? FindGameExecutable(SteamGame game)
    {
        var folder = Path.Combine(game.LibraryPath, "steamapps", "common", game.InstallDir);
        if (!Directory.Exists(folder))
            return null;

        string[] excluded =
        {
            "crash", "uninstall", "setup", "redist", "vcredist",
            "dxsetup", "unitycrashhandler", "easyanticheat", "battleye"
        };

        try
        {
            var candidates = new List<string>();
            candidates.AddRange(Directory.GetFiles(folder, "*.exe", SearchOption.TopDirectoryOnly));
            foreach (var sub in Directory.GetDirectories(folder))
            {
                try
                {
                    candidates.AddRange(Directory.GetFiles(sub, "*.exe", SearchOption.TopDirectoryOnly));
                }
                catch
                {
                    // Sous-dossier illisible : ignoré.
                }
            }

            return candidates
                .Where(f => !excluded.Any(e =>
                    Path.GetFileName(f).Contains(e, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(f => new FileInfo(f).Length)
                .FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }
}

public sealed class AudioVolumeRequest
{
    public float Volume { get; set; }
}

public sealed class AudioMuteRequest
{
    public bool Muted { get; set; }
}

public sealed class AudioDeviceRequest
{
    public string Type { get; set; } = "";
    public string DeviceId { get; set; } = "";
}

public static class PcActions
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool LockWorkStation();

    public static bool Lock() => LockWorkStation();

    public static void Start(string target)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = target,
            UseShellExecute = true
        });
    }

    public static bool TryValidateAppPath(string? path, out string candidate, out string message)
    {
        message = "";
        candidate = (path ?? "").Trim().Trim('"');

        if (candidate.Length == 0 || candidate.Length > 512)
        {
            message = "Chemin d'application invalide.";
            return false;
        }

        if (candidate.StartsWith(@"\\", StringComparison.Ordinal) ||
            !Path.IsPathFullyQualified(candidate))
        {
            message = "Donne le chemin complet du fichier sur le PC, par exemple C:\\Program Files\\Discord\\Discord.exe";
            return false;
        }

        var extension = Path.GetExtension(candidate);
        if (!extension.Equals(".exe", StringComparison.OrdinalIgnoreCase) &&
            !extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase))
        {
            message = "Seuls les fichiers .exe et les raccourcis .lnk peuvent être ouverts.";
            return false;
        }

        if (!File.Exists(candidate))
        {
            message = "Fichier introuvable sur le PC : vérifie le chemin du widget.";
            return false;
        }

        return true;
    }

    public static bool TryOpenApp(string? path, out string message)
    {
        if (!TryValidateAppPath(path, out var candidate, out message))
            return false;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = candidate,
                WorkingDirectory = Path.GetDirectoryName(candidate) ?? "",
                UseShellExecute = true
            });
            message = Path.GetFileNameWithoutExtension(candidate) + " ouvert sur le PC.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Windows n'a pas pu ouvrir l'application : " + ex.Message;
            return false;
        }
    }
}

public static class AudioControl
{
    public static IResult Get()
    {
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var output = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            using var microphone = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);

            return Results.Ok(new
            {
                success = true,
                output = new
                {
                    name = output.FriendlyName,
                    volume = Math.Round(output.AudioEndpointVolume.MasterVolumeLevelScalar * 100),
                    muted = output.AudioEndpointVolume.Mute
                },
                microphone = new
                {
                    name = microphone.FriendlyName,
                    volume = Math.Round(microphone.AudioEndpointVolume.MasterVolumeLevelScalar * 100),
                    muted = microphone.AudioEndpointVolume.Mute
                }
            });
        }
        catch (Exception ex)
        {
            return Results.Problem(
                title: "Lecture audio impossible",
                detail: ex.Message);
        }
    }

    public static IResult GetDevices()
    {
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            var outputs = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
                .Select(d => new { id = d.ID, name = d.FriendlyName }).ToList();
            var microphones = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active)
                .Select(d => new { id = d.ID, name = d.FriendlyName }).ToList();

            using var defaultOutput = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            using var defaultMicrophone = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);

            return Results.Ok(new
            {
                success = true,
                outputs,
                microphones,
                selectedOutput = defaultOutput.ID,
                selectedMicrophone = defaultMicrophone.ID
            });
        }
        catch (Exception ex)
        {
            return Results.Problem(title: "Détection des périphériques impossible", detail: ex.Message);
        }
    }

    public static IResult SetDefaultDevice(AudioDeviceRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.DeviceId))
            return Results.BadRequest(new { success = false, message = "Périphérique invalide." });

        var type = request.Type.Trim().ToLowerInvariant();
        if (type != "output" && type != "microphone")
            return Results.BadRequest(new { success = false, message = "Type de périphérique invalide." });

        try
        {
            using var enumerator = new MMDeviceEnumerator();
            var flow = type == "output" ? DataFlow.Render : DataFlow.Capture;
            using var device = enumerator.GetDevice(request.DeviceId);

            if (device.State != DeviceState.Active)
                return Results.BadRequest(new { success = false, message = "Ce périphérique n'est pas actif." });

            var validIds = enumerator.EnumerateAudioEndPoints(flow, DeviceState.Active)
                .Select(d => d.ID);
            if (!validIds.Contains(device.ID, StringComparer.OrdinalIgnoreCase))
                return Results.BadRequest(new { success = false, message = "Ce périphérique ne correspond pas au type demandé." });

            WindowsAudioPolicy.SetDefaultDevice(device.ID);

            return Results.Ok(new { success = true, message = "Périphérique Windows modifié." });
        }
        catch (Exception ex)
        {
            return Results.Problem(title: "Changement de périphérique impossible", detail: ex.Message);
        }
    }

    public static IResult SetOutputVolume(AudioVolumeRequest? request)
        => SetVolume(DataFlow.Render, request?.Volume);

    public static IResult SetMicrophoneVolume(AudioVolumeRequest? request)
        => SetVolume(DataFlow.Capture, request?.Volume);

    public static IResult SetOutputMute(AudioMuteRequest? request)
        => SetMute(DataFlow.Render, request?.Muted);

    public static IResult SetMicrophoneMute(AudioMuteRequest? request)
        => SetMute(DataFlow.Capture, request?.Muted);

    private static IResult SetVolume(DataFlow flow, float? requestedVolume)
    {
        if (requestedVolume is null ||
            float.IsNaN(requestedVolume.Value) ||
            float.IsInfinity(requestedVolume.Value))
            return Results.BadRequest(new { message = "Valeur de volume invalide." });

        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var device = enumerator.GetDefaultAudioEndpoint(
                flow,
                flow == DataFlow.Render ? Role.Multimedia : Role.Communications);

            device.AudioEndpointVolume.MasterVolumeLevelScalar =
                Math.Clamp(requestedVolume.Value, 0f, 100f) / 100f;

            return Results.Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return Results.Problem(title: "Modification du volume impossible", detail: ex.Message);
        }
    }

    private static IResult SetMute(DataFlow flow, bool? requestedMute)
    {
        if (requestedMute is null)
            return Results.BadRequest(new { message = "Valeur muet invalide." });

        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var device = enumerator.GetDefaultAudioEndpoint(
                flow,
                flow == DataFlow.Render ? Role.Multimedia : Role.Communications);

            device.AudioEndpointVolume.Mute = requestedMute.Value;
            return Results.Ok(new { success = true, muted = requestedMute.Value });
        }
        catch (Exception ex)
        {
            return Results.Problem(title: "Modification du mode muet impossible", detail: ex.Message);
        }
    }
}

internal static class WindowsAudioPolicy
{
    private static readonly Guid ClassId = new("F8679F50-850A-41CF-9C72-430F290290C8");

    public static void SetDefaultDevice(string deviceId)
    {
        var type = Type.GetTypeFromCLSID(ClassId, throwOnError: true)!;
        var instance = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException("Impossible de créer le contrôleur audio Windows.");

        try
        {
            var policy = (IPolicyConfig)instance;
            Marshal.ThrowExceptionForHR(policy.SetDefaultEndpoint(deviceId, ERole.Console));
            Marshal.ThrowExceptionForHR(policy.SetDefaultEndpoint(deviceId, ERole.Multimedia));
            Marshal.ThrowExceptionForHR(policy.SetDefaultEndpoint(deviceId, ERole.Communications));
        }
        finally
        {
            Marshal.ReleaseComObject(instance);
        }
    }

    [ComImport]
    [Guid("568B9108-44BF-40B4-9006-86AFE5B5A620")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IPolicyConfig
    {
        [PreserveSig] int GetMixFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr format);
        [PreserveSig] int GetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceId, int defaultFormat, IntPtr format);
        [PreserveSig] int ResetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceId);
        [PreserveSig] int SetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr format, IntPtr mixFormat);
        [PreserveSig] int GetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr defaultPeriod, IntPtr minimumPeriod);
        [PreserveSig] int SetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr period, IntPtr minimumPeriod);
        [PreserveSig] int GetShareMode([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr mode);
        [PreserveSig] int SetShareMode([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr mode);
        [PreserveSig] int GetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string deviceId, IntPtr key, IntPtr value);
        [PreserveSig] int SetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string deviceId, int store, IntPtr key, IntPtr value);
        [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string deviceId, ERole role);
        [PreserveSig] int SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string deviceId, int visible);
    }

    private enum ERole
    {
        Console = 0,
        Multimedia = 1,
        Communications = 2
    }
}

public static class Dashboard
{
    public static string Home => Page("Accueil", """
        <section class="hero">
            <div class="eyebrow">CENTRE DE CONTRÔLE PERSONNEL</div>
            <h2>Bienvenue dans NOVA'S PANEL</h2>
            <p>Ton PC, tes commandes, ton espace de contrôle.</p>
            <div class="status-pill"><span class="dot"></span> SERVEUR EN LIGNE</div>
        </section>
        <div class="grid">
            <article class="card"><div class="card-icon">🖥️</div><h3>Ordinateur</h3><p id="pc">Chargement...</p></article>
            <article class="card"><div class="card-icon">⚡</div><h3>Processeur</h3><p id="cpu">Chargement...</p></article>
            <article class="card"><div class="card-icon">💾</div><h3>Mémoire du panneau</h3><p id="ram">Chargement...</p></article>
            <article class="card"><div class="card-icon">🟢</div><h3>État</h3><p id="server">Connexion...</p></article>
        </div>
        <h3 class="section-title">SURVEILLANCE EN DIRECT</h3>
        <div class="grid">
            <article class="card"><div class="card-icon">⚡</div><h3>CPU</h3><p id="cpuLive">--%</p></article>
            <article class="card"><div class="card-icon">🎮</div><h3>Carte graphique</h3><p id="gpuLive">Détection...</p></article>
            <article class="card"><div class="card-icon">🌡️</div><h3>Température GPU</h3><p id="gpuTemp">--</p></article>
            <article class="card"><div class="card-icon">💾</div><h3>RAM système</h3><p id="ramLive">--</p></article>
            <article class="card"><div class="card-icon">⬇️</div><h3>Téléchargement</h3><p id="downloadLive">--</p></article>
            <article class="card"><div class="card-icon">⬆️</div><h3>Envoi</h3><p id="uploadLive">--</p></article>
        </div>
        <div class="quick-links">
            <a class="action-link" href="/commands">🎮 Ouvrir les commandes PC <span>→</span></a>
            <a class="action-link" href="/audio">🎙️ Ouvrir le contrôle audio <span>→</span></a>
        </div>
        <script>
        async function refreshStatus() {
            try {
                const response = await fetch('/api/status');
                if (!response.ok) throw new Error('Serveur indisponible');
                const data = await response.json();
                document.getElementById('pc').textContent = data.computer;
                document.getElementById('cpu').textContent = data.processors + ' processeurs logiques';
                document.getElementById('ram').textContent = data.panelMemoryMB + ' MB utilisés par NOVA';
                document.getElementById('server').textContent = 'En ligne · v' + data.version;
            } catch {
                document.getElementById('server').textContent = 'Déconnecté';
            }
        }
        async function refreshMonitor() {
            try {
                const response = await fetch('/api/monitor');
                if (!response.ok) throw new Error('Surveillance indisponible');
                const d = await response.json();
                document.getElementById('cpuLive').textContent = d.cpu.percent + '%';
                document.getElementById('gpuLive').textContent = (d.gpuName || 'GPU non détecté') + (d.gpuLoad == null ? '' : ' · ' + d.gpuLoad + '%');
                document.getElementById('gpuTemp').textContent = d.gpuTemperature == null ? 'Non disponible' : d.gpuTemperature + ' °C';
                document.getElementById('ramLive').textContent = d.ramUsed + ' / ' + d.ramTotal + ' Go (' + d.ramPercent + '%)';
                document.getElementById('downloadLive').textContent = d.download + ' Mb/s';
                document.getElementById('uploadLive').textContent = d.upload + ' Mb/s';
            } catch {
                document.getElementById('gpuLive').textContent = 'Indisponible';
            }
        }
        refreshStatus();
        refreshMonitor();
        setInterval(refreshStatus, 2500);
        setInterval(refreshMonitor, 2000);
        </script>
        """);

    public static string Commands => Page("Commandes PC", """
        <section class="page-heading">
            <div class="eyebrow">CONTRÔLE À DISTANCE</div>
            <h2>Commandes PC</h2>
            <p>Lance les applications et les outils Windows depuis ton téléphone.</p>
        </section>
        <h3 class="section-title">APPLICATIONS</h3>
        <div class="grid command-grid">
            <button class="command" onclick="run('explorer')"><span>📁</span><strong>Explorateur</strong><small>Fichiers et dossiers</small></button>
            <button class="command" onclick="run('notepad')"><span>📝</span><strong>Bloc-notes</strong><small>Éditeur de texte</small></button>
            <button class="command" onclick="run('calculator')"><span>🧮</span><strong>Calculatrice</strong><small>Calcul Windows</small></button>
            <button class="command" onclick="run('taskmanager')"><span>📊</span><strong>Gestionnaire des tâches</strong><small>Processus Windows</small></button>
            <button class="command" onclick="run('settings')"><span>⚙️</span><strong>Paramètres</strong><small>Réglages Windows</small></button>
            <button class="command" onclick="run('steam')"><span>🎮</span><strong>Steam</strong><small>Ouvrir Steam si installé</small></button>
            <button class="command" onclick="run('discord')"><span>💬</span><strong>Discord</strong><small>Ouvrir Discord si installé</small></button>
        </div>
        <h3 class="section-title">SYSTÈME</h3>
        <div class="grid">
            <button class="command danger" onclick="lockPC()"><span>🔒</span><strong>Verrouiller le PC</strong><small>Verrouillage immédiat de Windows</small></button>
        </div>
        <div id="actionStatus" class="notice" role="status">En attente d'une commande...</div>
        <script>
        async function run(action) {
            const box = document.getElementById('actionStatus');
            box.textContent = '⏳ Envoi de la commande...';
            try {
                const response = await fetch('/api/action', {
                    method: 'POST',
                    headers: {'Content-Type':'application/json'},
                    body: JSON.stringify({action:action})
                });
                const data = await response.json();
                if (!response.ok) throw new Error(data.detail || data.message || 'Commande refusée');
                box.textContent = '✓ ' + data.message;
            } catch (error) {
                box.textContent = '✕ ' + error.message;
            }
        }
        function lockPC() {
            if (confirm('Verrouiller ton ordinateur maintenant ?')) run('lock');
        }
        </script>
        """);

    public static string Audio => Page("Audio", """
        <section class="page-heading">
            <div class="eyebrow">PÉRIPHÉRIQUES WINDOWS</div>
            <h2>Contrôle audio</h2>
            <p>Règle le volume de la sortie audio et du microphone par défaut.</p>
        </section>
        <section class="card audio-card">
            <div class="audio-top"><div><div class="card-icon">🔊</div><h3>Sortie audio</h3><p id="outName" class="device-name">Détection...</p></div><strong id="outValue" class="volume-value">--%</strong></div>
            <label class="device-label" for="outputDevice">Périphérique utilisé</label>
            <select id="outputDevice" class="device-select"><option>Chargement...</option></select>
            <input id="outSlider" class="range" type="range" min="0" max="100" value="50">
            <button id="outMute" class="secondary-button" onclick="toggleMute('output')">Mettre en muet</button>
        </section>
        <section class="card audio-card">
            <div class="audio-top"><div><div class="card-icon">🎙️</div><h3>Microphone</h3><p id="micName" class="device-name">Détection...</p></div><strong id="micValue" class="volume-value">--%</strong></div>
            <label class="device-label" for="microphoneDevice">Microphone utilisé</label>
            <select id="microphoneDevice" class="device-select"><option>Chargement...</option></select>
            <input id="micSlider" class="range" type="range" min="0" max="100" value="50">
            <button id="micMute" class="secondary-button" onclick="toggleMute('microphone')">Désactiver le micro</button>
        </section>
        <div id="audioStatus" class="notice" role="status">Connexion au système audio...</div>
        <script>
        let audioState = null;
        let outputTimer = null;
        let microphoneTimer = null;

        async function api(url, body) {
            const options = body === undefined ? {} : {
                method:'POST',
                headers:{'Content-Type':'application/json'},
                body:JSON.stringify(body)
            };
            const response = await fetch(url, options);
            const data = await response.json();
            if (!response.ok) throw new Error(data.detail || data.message || 'Erreur');
            return data;
        }

        function audioMessage(message) {
            document.getElementById('audioStatus').textContent = message;
        }

        async function loadDevices() {
            try {
                const data = await api('/api/audio/devices');
                fillDeviceSelect('outputDevice', data.outputs, data.selectedOutput);
                fillDeviceSelect('microphoneDevice', data.microphones, data.selectedMicrophone);
            } catch (error) {
                audioMessage('Détection des périphériques : ' + error.message);
            }
        }

        function fillDeviceSelect(id, devices, selectedId) {
            const select = document.getElementById(id);
            const previous = select.value;
            select.innerHTML = '';
            for (const device of devices) {
                const option = document.createElement('option');
                option.value = device.id;
                option.textContent = device.name;
                select.appendChild(option);
            }
            if (devices.some(device => device.id === selectedId)) select.value = selectedId;
            else if (devices.some(device => device.id === previous)) select.value = previous;
            if (devices.length === 0) {
                const option = document.createElement('option');
                option.textContent = 'Aucun périphérique actif';
                select.appendChild(option);
            }
        }

        async function chooseDevice(type, deviceId) {
            if (!deviceId) return;
            audioMessage('⏳ Changement du périphérique...');
            try {
                await api('/api/audio/device', {type:type, deviceId:deviceId});
                await refreshAudio();
                await loadDevices();
                audioMessage('✓ Périphérique Windows modifié');
            } catch (error) {
                audioMessage('Erreur : ' + error.message);
                await loadDevices();
            }
        }

        async function refreshAudio() {
            try {
                const data = await api('/api/audio');
                audioState = data;
                document.getElementById('outName').textContent = data.output.name;
                document.getElementById('outValue').textContent = data.output.volume + '%';
                document.getElementById('outSlider').value = data.output.volume;
                document.getElementById('outMute').textContent = data.output.muted ? 'Réactiver le son' : 'Mettre en muet';

                document.getElementById('micName').textContent = data.microphone.name;
                document.getElementById('micValue').textContent = data.microphone.volume + '%';
                document.getElementById('micSlider').value = data.microphone.volume;
                document.getElementById('micMute').textContent = data.microphone.muted ? 'Réactiver le micro' : 'Désactiver le micro';
                audioMessage('● Audio connecté au PC');
            } catch (error) {
                audioMessage('Erreur audio : ' + error.message);
            }
        }

        async function setVolume(type, value) {
            const route = type === 'output' ? '/api/audio/output/volume' : '/api/audio/microphone/volume';
            try {
                await api(route, {volume:Number(value)});
                audioMessage('✓ Volume modifié');
            } catch (error) {
                audioMessage('Erreur : ' + error.message);
            }
        }

        function changeVolume(type, value) {
            const valueId = type === 'output' ? 'outValue' : 'micValue';
            document.getElementById(valueId).textContent = value + '%';
            const timerName = type === 'output' ? 'outputTimer' : 'microphoneTimer';
            if (type === 'output') {
                clearTimeout(outputTimer);
                outputTimer = setTimeout(() => setVolume(type, value), 130);
            } else {
                clearTimeout(microphoneTimer);
                microphoneTimer = setTimeout(() => setVolume(type, value), 130);
            }
        }

        async function toggleMute(type) {
            if (!audioState) return;
            const isOutput = type === 'output';
            const muted = !(isOutput ? audioState.output.muted : audioState.microphone.muted);
            const route = isOutput ? '/api/audio/output/mute' : '/api/audio/microphone/mute';
            try {
                await api(route, {muted:muted});
                await refreshAudio();
            } catch (error) {
                audioMessage('Erreur : ' + error.message);
            }
        }

        document.getElementById('outSlider').addEventListener('input', event => changeVolume('output', event.target.value));
        document.getElementById('micSlider').addEventListener('input', event => changeVolume('microphone', event.target.value));
        document.getElementById('outputDevice').addEventListener('change', event => chooseDevice('output', event.target.value));
        document.getElementById('microphoneDevice').addEventListener('change', event => chooseDevice('microphone', event.target.value));
        refreshAudio();
        loadDevices();
        setInterval(refreshAudio, 7000);
        setInterval(loadDevices, 15000);
        </script>
        """);

    private static string Page(string title, string content)
    {
        const string template = """
            <!DOCTYPE html>
            <html lang="fr">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <meta name="theme-color" content="#080910">
                <title>__TITLE__ — NOVA'S PANEL</title>
                <link rel="icon" href="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 64 64'%3E%3Cpath d='M32 3 56 17v30L32 61 8 47V17Z' fill='%23111321' stroke='%23a855f7' stroke-width='4'/%3E%3Cpath d='M22 44V20l20 24V20' fill='none' stroke='%2300d9ff' stroke-width='5' stroke-linecap='round'/%3E%3C/svg%3E">
                <style>
                    *{box-sizing:border-box}
                    body{margin:0;padding:22px;min-height:100vh;color:#f8f8ff;background:radial-gradient(ellipse at 12% 0%,#30134b 0%,transparent 42%),radial-gradient(ellipse at 92% 10%,#063449 0%,transparent 36%),#080910;font-family:Arial,sans-serif}
                    main{max-width:980px;margin:auto}
                    .brand{display:flex;align-items:center;gap:13px}
                    .nova-logo{width:52px;height:52px;border-radius:14px;object-fit:cover;filter:drop-shadow(0 0 10px rgba(168,85,247,.65))}
                    h1{font-size:29px;letter-spacing:1px;background:linear-gradient(90deg,#bd55ff,#00d9ff);-webkit-background-clip:text;background-clip:text;color:transparent;margin-bottom:6px}
                    h2{font-size:25px;margin:12px 0}
                    h3{margin:8px 0;color:#e5c9ff}
                    p{color:#aab0c2;line-height:1.5}
                    .eyebrow{font-size:10px;letter-spacing:2px;color:#65dfff;font-weight:bold}
                    .nav{display:flex;gap:18px;flex-wrap:wrap;margin:18px 0 25px}
                    .nav a{color:#73ddff;text-decoration:none;font-size:14px}
                    .hero,.card,.notice{border:1px solid #35334c;border-radius:17px;background:linear-gradient(145deg,#191a2b,#10121d);padding:20px}
                    .hero{padding:25px;margin-bottom:17px}
                    .status-pill{display:inline-flex;align-items:center;gap:9px;margin-top:8px;padding:8px 12px;border:1px solid #285b54;border-radius:30px;color:#8fffd4;font-size:11px}
                    .dot{width:8px;height:8px;background:#36e6a3;border-radius:50%;box-shadow:0 0 12px #36e6a3}
                    .grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(175px,1fr));gap:13px;margin:17px 0}
                    .card-icon{font-size:25px}
                    .card p{margin-bottom:0}
                    .quick-links{display:grid;grid-template-columns:repeat(auto-fit,minmax(220px,1fr));gap:12px;margin-top:18px}
                    .action-link{display:flex;justify-content:space-between;gap:10px;padding:17px;border:1px solid #38334f;border-radius:13px;background:#151727;color:#fff;text-decoration:none}
                    .action-link span{color:#00d9ff}
                    .section-title{margin-top:27px}
                    .command{display:flex;flex-direction:column;align-items:flex-start;gap:8px;min-height:120px;padding:17px;text-align:left;border:1px solid #35334c;border-radius:15px;background:linear-gradient(145deg,#191a2b,#10121d);color:#fff;cursor:pointer;transition:.18s}
                    .command span{font-size:25px}
                    .command strong{font-size:14px}
                    .command small{color:#aab0c2;font-size:11px}
                    .command:hover{border-color:#00d9ff;box-shadow:0 0 20px #00d9ff25;transform:translateY(-2px)}
                    .danger:hover{border-color:#ff658b;box-shadow:0 0 20px #ff658b22}
                    .notice{margin-top:18px;color:#c5c9d6}
                    .audio-card{margin:16px 0}
                    .audio-top{display:flex;justify-content:space-between;align-items:center;gap:15px}
                    .device-name{font-size:12px;overflow-wrap:anywhere}
                    .volume-value{font-size:25px;color:#79eaff}
                    .range{width:100%;margin:22px 0;accent-color:#00d9ff}
                    .device-label{display:block;margin:12px 0 7px;color:#65dfff;font-size:12px;font-weight:bold}
                    .device-select{width:100%;padding:12px;border:1px solid #45415f;border-radius:10px;background:#0d1020;color:#fff;font-size:14px;outline:none}
                    .device-select:focus{border-color:#00d9ff;box-shadow:0 0 12px #00d9ff35}
                    .secondary-button{padding:11px 15px;border:1px solid #5b3b78;border-radius:11px;background:linear-gradient(100deg,#54217a,#07536a);color:white;font-weight:bold;cursor:pointer}
                    @media(max-width:520px){body{padding:15px}h1{font-size:25px}.grid{grid-template-columns:repeat(2,minmax(0,1fr))}.hero{padding:18px}.command{padding:13px;min-height:115px}}
                </style>
            </head>
            <body>
                <main>
                    <div class="brand"><img class="nova-logo" src="/assets/nova-logo.webp" alt="Logo NOVA"><h1>NOVA'S PANEL</h1></div>
                    <p class="eyebrow">PC CONTROL CENTER · RGB EDITION</p>
                    <nav class="nav">
                        <a href="/">Accueil</a>
                        <a href="/commands">Commandes PC</a>
                        <a href="/audio">Audio</a>
                        <a href="/widgets">Widgets</a>
                    </nav>
                    __CONTENT__
                </main>
                <script>
                (function(){
                    const originalFetch = window.fetch.bind(window);
                    window.fetch = async function(url, options){
                        let response = await originalFetch(url, options);
                        if (response.status === 401) {
                            try {
                                const data = await response.clone().json();
                                if (data && data.pinRequired) {
                                    const pin = prompt("Code PIN requis pour contrôler le panneau :");
                                    if (pin) {
                                        const login = await originalFetch('/api/security/login', {
                                            method: 'POST',
                                            headers: {'Content-Type':'application/json'},
                                            body: JSON.stringify({pin: pin})
                                        });
                                        if (login.ok) response = await originalFetch(url, options);
                                    }
                                }
                            } catch {}
                        }
                        return response;
                    };
                })();
                </script>
            </body>
            </html>
            """;

        return template
            .Replace("__TITLE__", WebUtility.HtmlEncode(title), StringComparison.Ordinal)
            .Replace("__CONTENT__", content, StringComparison.Ordinal);
    }
}


public static class MonitorData
{
    private static long _previousIdle;
    private static long _previousKernel;
    private static long _previousUser;
    private static bool _hasCpuSample;
    private static readonly object CpuLock = new();

    private static long _previousReceived;
    private static long _previousSent;
    private static DateTime _previousNetworkTime = DateTime.MinValue;
    private static readonly object NetworkLock = new();

    public static double GetCpu()
    {
        lock (CpuLock)
        {
            if (!GetSystemTimes(out var idle, out var kernel, out var user))
                return 0;

            if (!_hasCpuSample)
            {
                _previousIdle = idle;
                _previousKernel = kernel;
                _previousUser = user;
                _hasCpuSample = true;
                return 0;
            }

            var idleDelta = idle - _previousIdle;
            var kernelDelta = kernel - _previousKernel;
            var userDelta = user - _previousUser;
            _previousIdle = idle;
            _previousKernel = kernel;
            _previousUser = user;

            var total = kernelDelta + userDelta;
            if (total <= 0) return 0;
            return Math.Round(Math.Clamp((total - idleDelta) * 100d / total, 0d, 100d), 1);
        }
    }

    public static (double Used, double Total) GetRam()
    {
        var memory = new MEMORYSTATUSEX();
        memory.dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>();
        if (!GlobalMemoryStatusEx(ref memory))
            return (0, 0);

        var used = memory.ullTotalPhys - memory.ullAvailPhys;
        return (Math.Round(used / 1024d / 1024d / 1024d, 1),
                Math.Round(memory.ullTotalPhys / 1024d / 1024d / 1024d, 1));
    }

    private static readonly object GpuLock = new();
    private static Computer? _gpuComputer;

    public static (string Name, double? Load, double? Temperature) GetGpu()
    {
        string name = "GPU non détecté";
        double? load = null;
        double? temperature = null;

        lock (GpuLock)
        {
            try
            {
                _gpuComputer ??= new Computer { IsGpuEnabled = true };
                if (!_gpuComputer.Hardware.Any())
                    _gpuComputer.Open();
                foreach (var hardware in _gpuComputer.Hardware)
                {
                    if (hardware.HardwareType != HardwareType.GpuAmd &&
                        hardware.HardwareType != HardwareType.GpuNvidia &&
                        hardware.HardwareType != HardwareType.GpuIntel)
                        continue;

                    hardware.Update();
                    name = hardware.Name;
                    foreach (var sensor in hardware.Sensors)
                    {
                        if (sensor.Value is null) continue;
                        if (sensor.SensorType == SensorType.Load &&
                            (sensor.Name.Contains("GPU Core", StringComparison.OrdinalIgnoreCase) || load is null))
                            load = Math.Round(sensor.Value.Value, 1);
                        if (sensor.SensorType == SensorType.Temperature &&
                            (sensor.Name.Contains("GPU", StringComparison.OrdinalIgnoreCase) || temperature is null))
                            temperature = Math.Round(sensor.Value.Value, 1);
                    }
                }
            }
            catch
            {
                // Certains pilotes ne publient pas tous les capteurs : les champs restent indisponibles.
                try { _gpuComputer?.Close(); } catch { }
                _gpuComputer = null;
            }
        }

        return (name, load, temperature);
    }

    public static (double Download, double Upload) GetNetwork()
    {
        lock (NetworkLock)
        {
            long received = 0;
            long sent = 0;
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up ||
                    nic.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                    nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                    continue;
                try
                {
                    var stats = nic.GetIPv4Statistics();
                    received += stats.BytesReceived;
                    sent += stats.BytesSent;
                }
                catch { }
            }

            var now = DateTime.UtcNow;
            if (_previousNetworkTime == DateTime.MinValue)
            {
                _previousReceived = received;
                _previousSent = sent;
                _previousNetworkTime = now;
                return (0, 0);
            }

            var seconds = (now - _previousNetworkTime).TotalSeconds;
            var download = seconds > 0 ? Math.Max(0, received - _previousReceived) * 8d / seconds / 1_000_000d : 0;
            var upload = seconds > 0 ? Math.Max(0, sent - _previousSent) * 8d / seconds / 1_000_000d : 0;
            _previousReceived = received;
            _previousSent = sent;
            _previousNetworkTime = now;
            return (Math.Round(download, 2), Math.Round(upload, 2));
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemTimes(out long idleTime, out long kernelTime, out long userTime);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);
}
