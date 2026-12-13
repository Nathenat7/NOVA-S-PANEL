package fr.novaspanel.app

import android.content.Context
import android.content.res.ColorStateList
import android.graphics.Color
import android.net.Uri
import android.os.Bundle
import android.view.Gravity
import android.view.View
import android.webkit.WebChromeClient
import android.webkit.WebView
import android.webkit.WebViewClient
import android.widget.Button
import android.widget.EditText
import android.widget.ImageView
import android.widget.LinearLayout
import android.widget.TextView
import android.widget.Toast
import androidx.activity.ComponentActivity
import com.journeyapps.barcodescanner.ScanContract
import com.journeyapps.barcodescanner.ScanOptions

/**
 * NOVA'S PANEL Android : affiche le panneau servi par le PC sur le même Wi-Fi.
 * Le QR affiché par NOVA permet l'appairage; l'adresse du PC peut aussi être saisie.
 * Appui long sur le titre pour changer d'adresse.
 */
class MainActivity : ComponentActivity() {

    private lateinit var webView: WebView
    private lateinit var appHeader: LinearLayout
    private lateinit var setupLayout: LinearLayout
    private lateinit var scannerTabButton: Button
    private lateinit var addressTabButton: Button
    private lateinit var scannerTabContent: LinearLayout
    private lateinit var addressTabContent: LinearLayout
    private lateinit var addressInput: EditText

    private val qrScanLauncher = registerForActivityResult(ScanContract()) { result ->
        result.contents?.let(::connectFromPairingQr)
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val root = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setBackgroundColor(Color.parseColor("#080910"))
        }

        val density = resources.displayMetrics.density
        appHeader = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            gravity = Gravity.CENTER_HORIZONTAL
        }
        val logoSize = (88 * density).toInt()
        val logo = ImageView(this).apply {
            setImageResource(R.drawable.nova_logo)
            contentDescription = "Logo NOVA'S PANEL"
            scaleType = ImageView.ScaleType.FIT_CENTER
        }
        appHeader.addView(
            logo,
            LinearLayout.LayoutParams(logoSize, logoSize).apply {
                gravity = Gravity.CENTER_HORIZONTAL
                topMargin = (14 * density).toInt()
            }
        )

        val title = TextView(this).apply {
            text = "NOVA'S PANEL"
            textSize = 20f
            setTextColor(Color.parseColor("#bd55ff"))
            gravity = Gravity.CENTER
            setPadding(24, 28, 24, 8)
            setOnLongClickListener {
                showSetup()
                true
            }
        }
        appHeader.addView(title)
        root.addView(appHeader)

        setupLayout = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(48, 24, 48, 24)
        }
        val help = TextView(this).apply {
            text = "Le PC et le téléphone doivent être sur le même Wi-Fi. Demande à NOVA " +
                "d'afficher le QR code d'appairage."
            setTextColor(Color.parseColor("#aab0c2"))
            textSize = 15f
        }
        val tabs = LinearLayout(this).apply {
            orientation = LinearLayout.HORIZONTAL
        }
        scannerTabButton = Button(this).apply {
            text = "Scanner"
            setTextColor(Color.WHITE)
            layoutParams = LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 1f)
            setOnClickListener { selectSetupTab(showScanner = true) }
        }
        addressTabButton = Button(this).apply {
            text = "Adresse PC"
            setTextColor(Color.WHITE)
            layoutParams = LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 1f)
            setOnClickListener { selectSetupTab(showScanner = false) }
        }
        tabs.addView(scannerTabButton)
        tabs.addView(addressTabButton)

        scannerTabContent = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
        }
        val scannerHelp = TextView(this).apply {
            text = "Sur le PC, demande à NOVA : « appairer mon téléphone », puis scanne le QR affiché."
            setTextColor(Color.parseColor("#aab0c2"))
            textSize = 15f
        }
        val scanButton = Button(this).apply {
            text = "Ouvrir le scanner QR"
            setOnClickListener {
                qrScanLauncher.launch(
                    ScanOptions().apply {
                        setDesiredBarcodeFormats(ScanOptions.QR_CODE)
                        setPrompt("Scanne le QR code d'appairage sur le PC")
                        setBeepEnabled(false)
                        setOrientationLocked(false)
                    }
                )
            }
        }
        scannerTabContent.addView(scannerHelp)
        scannerTabContent.addView(scanButton)

        addressTabContent = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            visibility = View.GONE
        }
        addressInput = EditText(this).apply {
            hint = "http://192.168.1.42:5073"
            setTextColor(Color.WHITE)
            setHintTextColor(Color.parseColor("#6b7280"))
            inputType = android.text.InputType.TYPE_CLASS_TEXT or
                android.text.InputType.TYPE_TEXT_VARIATION_URI
        }
        val connectButton = Button(this).apply {
            text = "Se connecter au PC"
            setOnClickListener { connect() }
        }
        addressTabContent.addView(addressInput)
        addressTabContent.addView(connectButton)
        setupLayout.addView(help)
        setupLayout.addView(tabs)
        setupLayout.addView(scannerTabContent)
        setupLayout.addView(addressTabContent)
        root.addView(setupLayout)
        selectSetupTab(showScanner = true)

        webView = WebView(this).apply {
            layoutParams = LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.MATCH_PARENT,
                0,
                1f
            )
            settings.javaScriptEnabled = true
            settings.domStorageEnabled = true
            settings.loadWithOverviewMode = true
            settings.useWideViewPort = true
            webViewClient = WebViewClient()
            webChromeClient = WebChromeClient()
            visibility = View.GONE
        }
        root.addView(webView)

        setContentView(root)

        val saved = getPreferences(Context.MODE_PRIVATE).getString(KEY_ADDRESS, null)
        if (!saved.isNullOrBlank()) {
            addressInput.setText(saved)
            loadPanel(saved)
        }
    }

    private fun connect() {
        var address = addressInput.text.toString().trim()
        if (address.isEmpty()) {
            Toast.makeText(this, "Donne l'adresse du PC", Toast.LENGTH_SHORT).show()
            return
        }
        if (!address.startsWith("http://") && !address.startsWith("https://")) {
            address = "http://$address"
        }
        if (!address.contains(":5073")) {
            address = address.trimEnd('/') + ":5073"
        }
        saveAndLoad(address)
    }

    private fun connectFromPairingQr(contents: String) {
        val address = Uri.parse(contents.trim())
        val pairingCode = address.getQueryParameter("pair")
        val isPairingUrl = address.scheme.equals("http", ignoreCase = true) &&
            !address.host.isNullOrBlank() &&
            address.port == PC_PORT &&
            address.path == "/widgets" &&
            pairingCode?.matches(Regex("\\d{6}")) == true

        if (!isPairingUrl) {
            Toast.makeText(
                this,
                "QR invalide. Scanne le QR d'appairage affiché dans NOVA'S PANEL sur le PC.",
                Toast.LENGTH_LONG
            ).show()
            return
        }

        saveAndLoad(address.toString())
        Toast.makeText(this, "QR lu : connexion et appairage en cours.", Toast.LENGTH_SHORT).show()
    }

    private fun saveAndLoad(address: String) {
        val uri = Uri.parse(address)
        val savedAddress = if (uri.getQueryParameter("pair") != null) {
            uri.buildUpon().clearQuery().build().toString()
        } else {
            address
        }
        getPreferences(Context.MODE_PRIVATE)
            .edit()
            .putString(KEY_ADDRESS, savedAddress)
            .apply()
        loadPanel(address)
    }

    private fun loadPanel(address: String) {
        appHeader.visibility = View.GONE
        setupLayout.visibility = View.GONE
        webView.visibility = View.VISIBLE
        webView.loadUrl(address)
    }

    private fun showSetup() {
        webView.visibility = View.GONE
        appHeader.visibility = View.VISIBLE
        setupLayout.visibility = View.VISIBLE
        selectSetupTab(showScanner = true)
    }

    private fun selectSetupTab(showScanner: Boolean) {
        scannerTabContent.visibility = if (showScanner) View.VISIBLE else View.GONE
        addressTabContent.visibility = if (showScanner) View.GONE else View.VISIBLE
        val selected = ColorStateList.valueOf(Color.parseColor("#7025a5"))
        val unselected = ColorStateList.valueOf(Color.parseColor("#29283a"))
        scannerTabButton.backgroundTintList = if (showScanner) selected else unselected
        addressTabButton.backgroundTintList = if (showScanner) unselected else selected
    }

    @Deprecated("Deprecated in Java")
    override fun onBackPressed() {
        if (webView.visibility == View.VISIBLE) {
            if (webView.canGoBack()) {
                webView.goBack()
            } else {
                showSetup()
            }
        } else {
            super.onBackPressed()
        }
    }

    companion object {
        private const val PC_PORT = 5073
        private const val KEY_ADDRESS = "pc_address"
    }
}
