# Ekran startowy PlayStation Edition

Nowy ekran jest przeznaczony wyłącznie na uruchomienie procesu gry. Późniejsze
przejścia mapy, obozu i walk używają dotychczasowych ekranów LoadingScreenMgr.

![Rzeczywisty pasek przy 75%](<C:/Users/brun1/Documents/ChatGPT/PS4 PORT/Reports/startup-bar-75.png>)

## Zasoby i renderowanie

- Tło Full HD: C:/Users/brun1/Documents/ChatGPT/PS4 PORT/PortOverlay/Assets/EpicPort/Resources/EpicConsole/PlayStationStartup1080.png
- Podglądy GPU: Reports/startup-bar-25.png oraz startup-bar-75.png.
- Pełny build: Reports/build-WindowsLab-native-startup-bar.json.
- Weryfikacja grafiki: Reports/startup-bar-render-audit.json.

Pasek składa się z oryginalnych sprite'ów GenericProgressBar_Body,
EnchantmentBar_Fill i GenericProgressBar_ProgressIndicator. NGUI generuje ich
geometrię i UV; wypełnienie jest osobnym elementem UI klipowanym według stanu
inicjalizacji. Znacznik przesuwa się wraz z końcem wypełnienia.

Postęp wynika z zakończonych etapów ClientInfo.LoadingTracking i rzeczywistego
udziału załadowanych scen. Wagi etapów przybliżają udział pracy; nie mierzą
pozostałego czasu ani bajtów. Nie korzysta z zegara ani FakeProgress. Podczas
synchronicznego ładowania Unity nie odświeża klatek, więc pasek może chwilowo stać.
Po inicjalizacji i zamknięciu starego startu kończy się na 100% i nie wraca przy
późniejszych ładowaniach.

## Projekt obrazu

Tryb: wbudowany imagegen, edycja wcześniej zaakceptowanego obrazu.
Oryginał edycji:
C:/Users/brun1/.codex/generated_images/01a20581-b57e-7c32-80d3-393700287ab7/exec-d69ed7b6-db28-4159-af00-108778a888a2.png

Polecenie edycji:

> Edit this approved loading-screen image with one small local change only: remove the bottom-center golden circular spinner and the complete text 'ŁADOWANIE...' immediately below it. Seamlessly reconstruct only the painted rocky ground underneath these two elements. Leave this lower-center region empty for a real runtime progress bar, but DO NOT draw a progress bar. Preserve the exact existing landscape, every bird, the composition, full 'ANGRY BIRDS EPIC' logo, 'PLAYSTATION EDITION' text, colors, resolution, and placement everywhere else. No new text or UI. This is a background clean-up, not a redesign.

Pipeline dopasował wynik edycji do dokładnego 1920x1080 przez skalowanie Lanczos.
Importer Unity zachowuje NPOT i rozdzielczość, bez kompresji oraz mipmap.
Obraz, fonty i binaria pozostają prywatne, wyłączone z repozytorium.
