# NOVA'S PANEL

Centre de contrôle et de surveillance PC : interface web RGB / Glass,
widgets personnalisables, commandes PC, contrôle audio, surveillance
CPU / GPU / RAM / réseau.

## Structure du dépôt

```
NOVAS-PANEL/
├── NovasPanel.PC/        Application PC (ASP.NET Core, .NET 10)
│   ├── Program.cs
│   ├── Widgets.cs
│   └── NovasPanel.PC.csproj
├── android/              Application Android (APK)
└── .github/workflows/    Construction automatique sur GitHub
    ├── pc-exe.yml        Produit NOVAS-PANEL.exe (Windows x64)
    └── android-apk.yml   Produit app-debug.apk (Android)
```

## Application PC (.exe)

GitHub construit un exécutable Windows autonome (aucune installation de
.NET requise sur le PC qui le lance) :

- Onglet **Actions** du dépôt → workflow **Application PC (.exe)** →
  **Run workflow**, ou pousse un tag `v1.0.0` pour créer une Release.
- Récupère `NOVAS-PANEL.exe` dans les artefacts du workflow ou la Release.
- Lance l'exe, puis ouvre `http://localhost:5073`.

En local, l'équivalent est :

```powershell
dotnet publish NovasPanel.PC -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

## Application Android (.apk)

L'app Android affiche le panneau servi par le PC (même Wi-Fi requis) :
au premier lancement, saisis l'adresse du PC, par exemple
`http://192.168.1.42:5073`. L'adresse est ensuite mémorisée.

- Onglet **Actions** → workflow **Application Android (.apk)** →
  **Run workflow**.
- Récupère `app-debug.apk` dans les artefacts, transfère-le sur le
  téléphone et installe-le (autoriser l'installation depuis cette source).
- APK de test signé avec la clé debug : parfait pour ton usage personnel.
  Une clé de signature personnelle sera nécessaire pour une distribution
  publique ou le Play Store.

## Sécurité

Le panneau écoute sur le réseau local (`0.0.0.0:5073`) sans
authentification : le garder sur un Wi-Fi de confiance et ne jamais
rediriger le port 5073 depuis la box vers Internet.
