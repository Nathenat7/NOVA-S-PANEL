package fr.novaspanel.app

import android.app.Activity
import android.content.Context
import android.graphics.Color
import android.os.Bundle
import android.view.Gravity
import android.view.View
import android.webkit.WebChromeClient
import android.webkit.WebView
import android.webkit.WebViewClient
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.TextView
import android.widget.Toast

/**
 * NOVA'S PANEL Android : affiche le panneau servi par le PC sur le même Wi-Fi.
 * Au premier lancement, l'utilisateur saisit l'adresse du PC
 * (par exemple http://192.168.1.42:5073), ensuite elle est mémorisée.
 * Appui long sur le titre pour changer d'adresse.
 */
class MainActivity : Activity() {

    private lateinit var webView: WebView
    private lateinit var setupLayout: LinearLayout
    private lateinit var addressInput: EditText

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val root = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setBackgroundColor(Color.parseColor("#080910"))
        }

        val title = TextView(this).apply {
            text = "✦ NOVA'S PANEL"
            textSize = 20f
            setTextColor(Color.parseColor("#bd55ff"))
            gravity = Gravity.CENTER
            setPadding(24, 28, 24, 8)
            setOnLongClickListener {
                showSetup()
                true
            }
        }
        root.addView(title)

        setupLayout = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(48, 24, 48, 24)
        }
        val help = TextView(this).apply {
            text = "Adresse du PC sur ton Wi-Fi, par exemple :\nhttp://192.168.1.42:5073\n\n" +
                "Le PC doit lancer NOVA'S PANEL et le téléphone être sur le même Wi-Fi."
            setTextColor(Color.parseColor("#aab0c2"))
            textSize = 15f
        }
        addressInput = EditText(this).apply {
            hint = "http://192.168.1.42:5073"
            setTextColor(Color.WHITE)
            setHintTextColor(Color.parseColor("#6b7280"))
            inputType = android.text.InputType.TYPE_TEXT_VARIATION_URI
        }
        val connectButton = Button(this).apply {
            text = "Se connecter au PC"
            setOnClickListener { connect() }
        }
        setupLayout.addView(help)
        setupLayout.addView(addressInput)
        setupLayout.addView(connectButton)
        root.addView(setupLayout)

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
        getPreferences(Context.MODE_PRIVATE)
            .edit()
            .putString(KEY_ADDRESS, address)
            .apply()
        loadPanel(address)
    }

    private fun loadPanel(address: String) {
        setupLayout.visibility = View.GONE
        webView.visibility = View.VISIBLE
        webView.loadUrl(address)
    }

    private fun showSetup() {
        webView.visibility = View.GONE
        setupLayout.visibility = View.VISIBLE
    }

    @Deprecated("Deprecated in Java")
    override fun onBackPressed() {
        if (webView.visibility == View.VISIBLE && webView.canGoBack()) {
            webView.goBack()
        } else {
            super.onBackPressed()
        }
    }

    companion object {
        private const val KEY_ADDRESS = "pc_address"
    }
}
