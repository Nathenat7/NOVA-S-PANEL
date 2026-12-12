# ✦ NOVA'S PANEL

Centre de contrôle PC futuriste, par Nathan, avec NOVA le robot assistant.

## Fonctionnalités
- Surveillance en direct : CPU, GPU, température, RAM, réseau, disque, durée de fonctionnement, avec graphiques
- Widgets personnalisables : dispositions multiples, formes spéciales (L, T, S, Z, barre, carré) avec contours, thèmes NOVA / Glass, forme Glaçon
- Jeux Steam détectés automatiquement avec leurs logos, applications personnalisées avec vraie icône
- Commandes PC, contrôle audio et microphone
- Notifications intégrées, code PIN optionnel pour le téléphone
- Mode édition propre
- NOVA, robot assistant : intro guidée, réponses sur le PC, actions, connaissances, notes et rappels

## Lancer le panneau
```bat
dotnet run --urls http://0.0.0.0:5073
```
Puis ouvrir http://localhost:5073 — depuis le téléphone, utiliser l'adresse IP locale du PC sur le même Wi-Fi.

## Applications
- **PC (.exe)** : workflow GitHub Actions `pc-exe.yml`, artefact Windows autonome
- **Android (.apk)** : workflow `android-apk.yml`, application WebView qui demande l'adresse du PC

## Sécurité
Garder le panneau sur un Wi-Fi de confiance, ne jamais rediriger le port 5073 depuis la box, et activer le code PIN pour l'accès téléphone.
