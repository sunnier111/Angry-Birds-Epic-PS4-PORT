## 24 listopada — grafika zaznaczenia i gniazdo: selection-blue

Użytkownik potwierdził zamknięcie Orbis-Win i ponownie zlecił poprawienie oraz
przesłanie zmian. Implementacja: alternatywny atlas poziomów z załącznika
Hotspots_01.png (512x512 RGBA, SHA256
5b34e26b984b49183d5963d9688c4b9dedcde93d5f95e4e442469fa36c30d4f0),
przywracanie poprzednich per-renderer property blocks po zmianie zaznaczenia,
obrys alfa sylwetki postaci oraz niebieski obrys przycisków i obiektów gniazda.
Zniknęły żółte prostokąty i małe strzałki. Maski przycisków wykorzystują geometrię
NGUI z UV, w tym zaokrąglenia i dziewięcioczęściowe sprite'y. Atlas z załącznika
jest prywatny i wykluczony z repozytorium przez .gitignore.

Dodano wybór CharacterControllerCamp i aktywnych CampProp oraz X wywołujące
oryginalne OnTouchClicked. CampProp.PortCanSelect zachowuje blokadę kliknięć gry,
stan inicjalizacji i istnienie modelu. Okno potwierdzenia wyklucza obiekty gniazda;
obowiązują filtry kolizji, widoczności i samouczka.

Pierwszy player selection-art miał odwrócone w pionie obrysy, pokazane przez
użytkownika na zrzutach. NIE WYSŁANO go. Poprawka: projekcja ekranowa maski bez
odwrócenia RT przy bezpośrednim wyświetlaniu w GUI. Obrys postaci ograniczono do
CharacterAssetController, pomijając pasek zdrowia. Użytkownik potwierdził na PC:
„Tak, pokrywają się”. Agent obserwował zgodny niebieski obrys przycisku wejścia
do gniazda, opcji i sklepu w gnieździe, wejście do gniazda przez X oraz atlas
wybranego poziomu. Raport Reports/pc-selection-blue-verification.json;
obraz Reports/selection-blue-button.png. Test PID15356 zamknięty, przechwytywanie
node_repl zresetowane; postęp labu zachowany w Artifacts/pc-selection-blue-tested-save,
poprzedni izolowany zapis PC przywrócony. Oryginalny profil EpicPC nietknięty.

Pełny build Unity 2021.3.6f1 zaliczony:
Reports/build-WindowsLab-selection-blue.json. Testy: sterowanie 14/14 (w tym
4 nowe przypadki gniazda), wybór 17/17, komiks/film 11/11, PreparationGuard 6/6.
Testy przepływu mają kontrolowaną granicę renderowania i nie testują shaderów;
zgodność obrazu oceniono osobno w playerze PC. Łącznie 32 adaptacje źródła.
Dokumentacja sterowania: docs/CONTROLLER.md.

Pull przed aktualizacją pobrał 5 zmienionych z 2611 plików konsoli. Archiwum
aktualnego zapisu i rejestru Artifacts/ps4-save-before-selection-blue.tar.gz,
SHA256 ed1c750e0e1edd5f7352e60d4ca841747340e7b431689c82740926400a089807.
Walidacja lokalnego pełnego playera: 792 pliki, zero blokad
(Reports/orbis-win-selection-blue-validation.json).

