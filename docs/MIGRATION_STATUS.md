# Status portu Angry Birds Epic na PS4

## 24 listopada — One-PKG zainstalowany, start nieudany; nowa ikona przygotowana

Zbudowano `Artifacts/AngryBirdsEpic-PS4-OnePkg.pkg`: 2,143,354,880 bajtów,
SHA-256 `B65C54E522CFC9F8CB6E61E8A18B9982C9BD91286C642DC162AE03C0E61B8A9C`.
PKG zawiera 792 pliki WindowsLab oraz Orbis-Win v0.0.9 jako osadzony runtime.
Statyczne sprawdzenie digestu/metadanych PKG i odczyt zwrotny z FTP ze zgodnym
SHA-256 zakończone. GoldHEN dodał pakiet do Pobranych; po weryfikacji pojawiła
się kafelka `ABEP00001`, a FTP potwierdza pełny `app.pkg` (2,143,354,880 B),
metadane oraz ikonę. Start z XMB zwrócił `CE-30008-1` („Nie można uruchomić
aplikacji”), więc łańcuch eboot → bootstrap → runtime nie jest zaliczony.
Profil `epic-port-bundled.profile` jest odrębnie wystawiony w
`/data/prospero-win/profiles/`; jego hash po FTP jest zgodny. Szczegóły:
`Reports/one-pkg-console-staging.json`, `Reports/one-pkg-launch-attempt.json`.

Oddzielna aplikacja Orbis-Win nie jest wymagana do instalacji/uruchomienia tej
kafelki — runtime jest dołączony do PKG. Nadal wymagany jest kompletny istniejący
Wine prefix `/data/prospero-win/prefixes/epic-port-lab`; pakiet go nie zawiera
i korzysta z istniejącego profilu gry/zapisów bez ich nadpisania. Jest to
WindowsLab uruchamiany eksperymentalnym runtime'em homebrew, nie natywny build
Unity PS4. Użytkownik przekazał nową ikonę do następnego PKG; przeskalowano ją
do 512×512 RGB (`Artifacts/AngryBirdsEpic-PS4-AppIcon.png`, SHA-256
`4D54B46C21DDFA79596F8EDC9EC3462364609D644A276487621476CEA1EAD1B1`).
Builder używa jej teraz domyślnie. Najpierw naprawić błąd startu, potem zbudować
i ponownie przetestować. Patrz także `docs/HANDOFF.md`.

## 24 listopada — poprawka cen Lucky Coin / dostępności Elite przygotowana

Użytkownik potwierdził, że poprzednio przesłana implementacja cen nie działała,
a oferta Elite nie obejmowała wszystkich klas. Przyczyna cen: wcześniejszy kod
próbował modyfikować niewłaściwy typ rekordów ofert. Nowa implementacja dodaje
oferty zakupowe w sklepie miękkiej waluty, z zawartością 5/50/500 Lucky Coins
i ceną 100/900/8000 złota; zakup i widok korzystają z tych samych wymagań.
Widoczność Elite wylicza właściwego ptaka, klasę bazową oraz brak posiadanej
skórki, pomija blokadę `unlock_skins` i sprzedaż. Dwa sztuczne duplikaty błędnie
przypisane do białego ptaka są ukryte.

WindowsLab zbudowany w przypiętym Unity 2021.3.6f1:
`Reports/build-WindowsLab-coin-store-fix.json`. Staging Orbis-Win zwalidowany
bez blockerów. Po potwierdzeniu zamknięcia gry pobrano 5 nowszych plików PS4,
zachowano kopię zapisu, wysłano 3 pliki gry i odczytano SHA przez FTP:
`Reports/ps4-coin-store-fix-verified.json`. Usuniętych plików: 0.
Nie wykonano nowego testu gry po aktualizacji; to WindowsLab przez Orbis-Win,
a nie natywny build Unity dla PS4.

## 24 listopada — sklep Lucky Coin / Elite przesłany do prefiksu Orbis-Win

Port ustawia ceny paczek Lucky Coin: x5 = 100, x50 = 900, x500 = 8000.
Skórki Elite w sklepie klasowym są dostępne po zakupie odpowiedniej klasy,
bez wcześniejszego odblokowania `unlock_skins` ani oczekiwania na promocję.
Warunek zakupu nadal wymaga bazowej klasy i ceny w Lucky Coins.

PreparationGuard 6/6. Build WindowsLab w Unity 2021.3.6f1: built, ExitCode 0;
zweryfikowany player x86_64 792 pliki, zero blokad. FTP readback: 3 pliki
wysłane, zero usunięć, bez force/delete/trust-size. Zmienione 8 plików
(3 pliki buildu i 5 bieżących plików profilu/rejestru/logów), SHA-256 pełny;
profil i 8 plików zapisu/rejestru zgodne z kopią sprzed transferu. Archiwum:
`Artifacts/ps4-save-before-shop-changes.tar.gz`, SHA-256
`0a956534dccbd31c7cebe2c12779891bb864239c2e98f25633020a4ce9fc274e`.

Zakres platformy pozostaje eksperymentalny: to WindowsLab przez Orbis-Win,
nie natywny backend PS4. Implementacja i kompilacja są potwierdzone;
nie wykonano live testu desktopowego nowego sklepu ani obserwacji gameplayu
na PS4. Potwierdzenie działania cen i zakupów Elite wymaga uruchomienia gry.
Raporty: `Reports/build-WindowsLab-shop-changes-elevated.json`,
`Reports/orbis-win-shop-changes-validation.json`,
`Reports/ps4-shop-changes-verified.json`.
Zbiorczy stan: `Reports/shop-changes-status.json`.

## 24 listopada — native-startup-bar PRZESŁANY i zweryfikowany

Aktualna wersja PS4 to native-startup-bar; zastępuje selection-blue. Użytkownik
potwierdził zamknięcie Orbis-Win przed aktualizacją. Pull pobrał 5 zmienionych
plików, stan zapisu/rejestru zachowany w
Artifacts/ps4-save-before-native-startup-bar.tar.gz, SHA256
bd0d4dee31514e82fd0a2957cdbe7d035837bf42c5814eafb5c010a4e461f6fa.
Walidacja pełnego playera: 792 pliki, zero blokad. Push: 484 z 2611 plików,
1.05 GiB, zero usunięć, bez force/delete. Odczyt SHA wszystkich zmienionych
plików (także resources.assets.resS), profilu, link table i 8 plików użytkownika/
rejestru zaliczony: Reports/ps4-native-startup-bar-verified.json. Zapis niezmieniony.

Ekran PlayStation Edition w dokładnym 1920x1080 jest wyłącznie na start procesu
gry. Wcześniej zatwierdzony projekt zachowano, z tła usunięto nadrukowany napis
ŁADOWANIE i spinner. Pasek to osobne UI z oryginalnej geometrii NGUI i atlasów:
GenericProgressBar_Body, EnchantmentBar_Fill oraz progress indicator. Model
StartupProgressState bierze faktyczne ukończenie etapów i scen; nie używa
FakeProgress/czasu. Wagi etapów przybliżają udział pracy, nie czas/bajty.
Przy synchronicznym ładowaniu pasek może stać do następnej klatki. 100% wymaga
zainicjalizowanej gry i zamknięcia natywnego startu. Po ukończeniu nakładka
nie włącza się ponownie; pozostałe loadingi zachowują oryginalny wygląd.
Reports/loading-screen-design.md zawiera podgląd, pochodzenie i prompt.

W tej przesyłce są też wcześniejsze niewysłane poprawki: kolor wybranego ptaka
od razu turkusowy, obrysy postaci wyłącznie podczas wybierania akcji, native-font
hints bez panelu, izolacja fokusu sklepu od mapy, poziome odkrywanie ofert i
blokada zatwierdzeń podczas animacji sklepu. Zmniejszono maski obrysów do obszaru
obiektu, ponownie używa się buforów/list/indeksów; informacyjne logi bez stosów,
błędy i ostrzeżenia zachowują diagnostykę. job-worker-count 1 zachowane.
Nie deklarować usunięcia wszystkich ścinek — brak nowego pomiaru FPS na PS4.

Sprawdzenia: 33 focus/crop/startup, 19 kontrolera, 7 cyklu życia rzeczywistego
ConsoleLoadingVisual z granicami testowymi, 6 PreparationGuard, 10 build launcher.
GPU Unity2021 D3D11: oryginalne sprite'y paska przy 25%/75%, 1920x1080;
liczba niebieskich pikseli 9436/29079, raport startup-bar-render-audit.json.
Pełny build Unity2021.3.6f1 zaliczony: build-WindowsLab-native-startup-bar.json.
Końcowy audyt GPU ponowiony z exit0 po ograniczeniu go do jawnego polecenia
-epic-startup-audit (zwykłe menu Build nie przełącza scen edytora).
Oryginalna scena ContentLoader po audycie zgodna z referencją.
Pełna kontrola: 28882 pliki, 34 zaplanowane adaptacje, 12 fontów,
0 nieoczekiwanych zmian — Reports/native-startup-bar-reference-check.log.

Nie wykonano aktualnego live boot/gameplay na PC ani obserwacji sprzętowej PS4;
nowy pasek ma audyt GPU i testy kodu, a nie sprzętowe zaliczenie. Test PC poprzedniej
wersji potwierdził font bez tła, ale został przerwany fizycznym Escape. Obecny
workflow nie używał CUA, nie ma aktywnego przechwytywania. Proces2752 zamknięty,
postęp labu w Artifacts/pc-native-startup-bar-tested-save, wcześniejszy izolowany
zapis przywrócony. Oryginalny EpicPC nietknięty. Referencja nietknięta, praca prywatna.
Pozostaje odziedziczone ostrzeżenie Idle i brak zdalnego kanału obrazu/pada PS4.

Nie ukrywać wcześniejszych prób: pierwszy audyt szukał paska pod błędnym rootem,
drugi użył Null graphics, trzeci trafił na pusty eksport Sprites/Default w
referencji. Wszystkie zakończyły się błędem i nie były wysłane. Raporty
build-WindowsLab-native-startup-bar-first-failed.json,
-null-graphics-failed.json i -exported-shader-failed.json oraz odpowiadające logi
zachowane. Końcowy audyt używa rzeczywistego D3D11 i działającego shadera UI.


## 24 listopada — pasek startowy i ekran Full HD (weryfikacja trwa)

Najnowsze żądanie: zastąpić nadrukowane ŁADOWANIE/spinner rzeczywistym starym
paskiem; ekran PlayStation wyłącznie na start gry, późniejsze loadingi oryginalne.
Obraz wyczyszczony przez imagegen bez przebudowy logotypu, następnie przygotowany
przez pipeline assetów do dokładnego 1920x1080. Prywatny zasób:
PortOverlay/Assets/EpicPort/Resources/EpicConsole/PlayStationStartup1080.png.
Zachowano wcześniejszy zaakceptowany obraz. Importer NPOT=None, bez mipmap
i bez kompresji; audyt Unity już potwierdził wymiary 1920x1080.

ConsoleLoadingVisual.DrawStartup ma jednorazowe zakończenie; ConsoleControls
później pozostawia natywne ekrany ładowania bez nakładki. StartupProgressState
korzysta z faktycznie zakończonych ClientInfo.LoadingTracking (same klucze,
bez wartości czasu) i odsetka załadowanych scen. Nie używa FakeProgress ani
upływu czasu. Wagi etapów są przybliżonym udziałem pracy, nie pomiarem bajtów
lub czasu pozostałego. Pasek nie cofa się; 100% dopiero po inicjalizacji gry
i zniknięciu oryginalnego startu. Późniejszy loading nie wznawia tego modelu.
SceneLoadingMgr.PortStartupSceneProgress dodany przez Prepare-Port (34 adaptacje).

NativeLoadingSprite bierze dokładną geometrię OnFill i UV oraz kolory natywnych
GenericProgressBar_Body, EnchantmentBar_Fill, GenericProgressBar_ProgressIndicator.
Pasek jest osobnym UI nad tłem; wypełnienie klipowane do postępu, znacznik się
przemieszcza. Pierwszy audyt Unity wykrył błędny korzeń wyszukiwania: pasek jest
rodzeństwem m_contentLoaderUI, nie jego dzieckiem. Poprawiono na wspólnego rodzica
w kodzie i audycie. Pierwszy błąd zachowany w
Reports/UnityBuild-WindowsLab-6d2e57b787d149f9bec5f1b0e8f97549.log.

Testy: 33 focus/crop/startup, 19 przepływu sterowania, 6 PreparationGuard.
Raporty Reports/startup-bar-*. Pełny build i audyt GPU 25%/75% są ponawiane:
Reports/build-WindowsLab-native-startup-bar.json. Audyt generuje preview PNG
Reports/startup-bar-25.png i -75.png oraz startup-bar-render-audit.json.
Nie wysyłać przed pomyślnym audytem. Nie było jeszcze transferu nowych zmian;
PS4 nadal ma selection-blue. Poprzedni proces testowy2752 zamknięty.
Nie używano CUA w tym podejściu, więc nie ma aktywnego przechwytywania ekranu.
Zapis labu sprzed wszystkich prób nadal w Artifacts/pc-save-before-shop-polish.


## 24 listopada — nowa aktualizacja w przygotowaniu (jeszcze NIE na PS4)

Konsola ma nadal selection-blue (ostatni zweryfikowany transfer). Build
shop-polish powstał, ale test PC został przerwany fizycznym Escape; NIE wysłany.
Obecna kontynuacja obejmuje także poprawki sklepu: izolacja jego fokusu od mapy,
poziome odkrywanie ofert, blokada zatwierdzeń podczas animacji, natychmiastowy
kolor wybranego ptaka. Testy czerwone i zielone: Reports/shop-polish-red.log,
Reports/shop-polish-green.log.

Nowe zmiany: obrysy tylko podczas wyboru akcji (m_BirdTurnStarted, brak kolejki
akcji, blokad i auto-battle); font AngryBirds-Regular z referencji zamiast
GUI.Box; maski obrysu ograniczone do obszaru obiektu, ponownie używane listy,
command buffer i indeksy siatki. Informacyjne logi bez stack trace, błędy zachowują
swoje stosy. Brak pomiaru FPS sprzętu — nie twierdzić, że usunięto wszystkie ścinki.
33 adaptacje źródła, referencja i oryginalny profil EpicPC zachowane.

Użytkownik zobaczył projekt imagegen i zaakceptował go: „Tak, wdrażaj ten projekt”.
Zatwierdzony obraz w prywatnym PortOverlay/Assets/EpicPort/Resources/EpicConsole/
PlayStationLoading.png. Oryginał narzędzia:
C:/Users/brun1/.codex/generated_images/01a20581-b57e-7c32-80d3-393700287ab7/exec-0dbd7b7b-d3c5-4a40-b0ba-3c4e64b5180a.png.
Nowy kod ConsoleLoadingVisual pokazuje go tylko podczas ładowania i startu.
Obraz oraz font wykluczone z repozytorium. Ekran NIE został jeszcze przesłany.
Aktualnie budowany Reports/build-WindowsLab-console-performance.json.

Test labu PC: sprzed prób zachowano Artifacts/pc-save-before-shop-polish;
poprzednie własne procesy 22176 i 4860 zakończone. Przed końcem testu zachować
bieżący zapis labu w nowym archiwum, przywrócić tę kopię i zresetować node_repl
(żółta obwódka). Oryginalny EpicPC nietknięty. Sky: po każdym get_window_state
aktualizować window = state.window, aby nie używać starego stanu wejścia.
Użytkownikowi wyjaśniono, że fizyczny Escape zatrzymuje automatyzację.

Po pomyślnym teście PC potrzebne świeże potwierdzenie zamknięcia Orbis-Win przed
pull/kopią aktualnego zapisu/stage/walidacją/push i SHA read-back. Poprzednie
zamknięcie dotyczyło starszego transferu; użytkownik odtąd testował konsolę.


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

Push zakończony: 484 z 2611 plików, 1.04 GiB, 0 usunięć. Odczyt SHA-256
WSZYSTKICH zmienionych plików (w tym resources.assets.resS), profilu i tabeli
symlinków zaliczony. Również 8 plików użytkownika/rejestru odczytano i porównano
z kopią sprzed aktualizacji: zapis niezmieniony. Raport:
Reports/ps4-selection-blue-verified.json. Nowy manifest odpowiada wszystkim
792 plikom zwalidowanego buildu. Ta wersja zastępuje controller-polish.
Kontrola referencji: 28882 pliki, 32 zaplanowane adaptacje, 12 fontów,
0 nieoczekiwanych zmian (Reports/reference-integrity.json).

Nie wykonano nowej obserwacji sprzętowej PS4. Runtime i kanał zdalnego obrazu/
pada nie zostały zmienione. Wciąż pozostaje odziedziczone ostrzeżenie Idle.
Następny test sprzętowy: wygląd obrysów, gniazdo (ptaki/obiekty), pełna walka,
zapis i restart. Udany transfer i test PC nie są takim testem.


## 24 listopada — poprawki obsługi pada i szczegóły L2 PRZESŁANE

Najnowszy build: Reports/build-WindowsLab-controller-polish.json, Unity
2021.3.6f1, exit 0. Poprawiono priorytet okien potwierdzeń względem komiksu/filmu,
pojedyncze wywołanie przycisku bez pozostawiania stanu wciśnięcia, brak kliknięcia
w tło po otwarciu popupu i kasowanie nieaktualnej akcji po utracie tury.
W popupie domyślnie wybierane jest anulowanie. Ręczny wybór przeciwnika pozostaje
stabilny. L2 otwiera/zamyka istniejące informacje o podświetlonej postaci;
kółko najpierw zamyka te informacje. Profil zawiera l2=h; job-worker-count 1
pozostaje. Instrukcja: docs/CONTROLLER.md.

Sprawdzenia: focus 17/17, przepływ rzeczywistej klasy sterowania z granicami
Unity 10/10, wejście 14/14, komiks/film 11/11, lokalne zasoby 10/10,
PreparationGuard 6/6. Test PC: szczegóły ptaka i przeciwnika, blokada X podczas
szczegółów, zamknięcie kółkiem i późniejszy zaakceptowany atak. Raport:
Reports/pc-controller-polish-smoke.json. Nie ukończono w tej próbie pełnej walki;
powrót w początkowym samouczku nie otworzył popupu, więc popup sprawdzono tylko
w testach klasy sterowania. Poprzedni izolowany zapis PC przywrócono, nowy test
zarchiwizowano. Dokładny proces zamknięty, node_repl zresetowany (obwódka).

PS4: pull 0/2611 zmian, kopia users i rejestru
Artifacts/ps4-save-before-controller-polish.tar.gz. Walidacja 792 plików bez
blokad. Push 3/2611 plików, 0 usunięć, bez force/delete; profil także odczytany
i zgodny. Reports/ps4-controller-polish-verified.json potwierdza SHA zmienionych
plików, profilu, tabeli dowiązań oraz wszystkich 8 plików użytkownika/rejestru.
Zapis niezmieniony. Ta aktualizacja zastępuje wcześniejszy console-final.

Brak nowej obserwacji sprzętowej PS4: zdalny kanał uruchomienia/obrazu/pada nadal
niedostępny. Nie prosić użytkownika o TV podczas jego nieobecności. Pozostaje
odziedziczone ostrzeżenie animacji Idle; tekstowy audyt 161 domyślnych animacji
nie wykazał brakującej nazwy, ale nie rozwiązuje ostrzeżenia runtime.


## 24 listopada — próba samodzielnego testu zdalnego

Użytkownik jest poza domem i polecił samodzielne sterowanie PS4. Test sprzętowy
NIE został uruchomiony. Sprawdzono zainstalowany Sony PS Remote Play 9.5.0.08040:
ma zapis PS4-856, lecz próba kończy się komunikatem braku połączenia; lokalne
wyszukiwanie przechodziło w internetowe. Unicast discovery UDP 987 nie odpowiedział
zarówno z Windows, jak i kontenera. Nie zmieniano zapory, PSN ani firmware.

FTP działa; TCP 9295 odpowiada, ale samo to nie dowodzi działającej sesji.
Końcowy test TCP: 9020 i 9090 zamknięte. Zainstalowany runtime ma script=0,
więc jego makra wymagają osobnego buildu i uruchomienia aplikacji. Powstał mały
jednorazowy pomocnik raportujący dostępność funkcji uruchamiania, zbudowany
z otwartego Scene-Collective/ps4-payload-sdk przypiętego do
fd4f7299d1da5f5601c164a02b6d6d019ac8630a. Nie wprowadza patchy ani zmian
uprawnień. NIE WYSŁANO go: connect TCP 9090 odmówione przed sendall. Nie zakładać,
że jest na konsoli ani że wykonał się choćby natywny probe. Kod i binaria są
wyłącznie w ignorowanym Artifacts/ps4-remote-probe. Raport dokładnej próby:
Reports/ps4-autonomous-access-attempt.json.

Nowy build gry nadal jest prywatnie zainstalowany i ma zweryfikowane hashe
(Reports/ps4-console-final-verified.json). Zapisy niezmienione. Brak obecnie
potwierdzonego działającego kanału zdalnego uruchamiania, obrazu i pada.
Nie prosić użytkownika o obserwację TV, kiedy pozostaje poza domem; najpierw
potrzebny działający zdalny kanał. Nie nazywać testów PC ani transferu testem PS4.
Po próbach przechwytywanie node_repl zostało zresetowane (żółta obwódka).

## 24 listopada — finalny build PRZESŁANY i sprawdzony

Użytkownik potwierdził zamknięcie Orbis-Win i zlecił transfer. Pull exit 0:
0 zmienionych z 2611 plików. Zapis i rejestr zachowano w
Artifacts/ps4-save-before-console-final.tar.gz, SHA-256
27fc94cac132ba2356fe47cf0d4fc5e32ee8abd08bb43054e85e587a18d91648.
Walidacja pełnego playera: 792 pliki, 0 blokad
(Reports/orbis-win-console-final-validation.json).

Push zakończony: 3 z 2611 plików wysłane, 0 usunięć, bez force/delete.
Reports/ps4-console-final-push.log. Odczyt z PS4 zaliczony:
Reports/ps4-console-final-verified.json — SHA-256 Assembly-CSharp.dll, .pdb,
boot.config i profilu, 8 plików użytkownika/rejestru oraz tabela dowiązań.
Manifest po transferze odpowiada wszystkim plikom walidowanego finalnego buildu.
Na konsoli są już poprawka chili w samouczku i odblokowanie komiksu po anulowaniu
popupu wyjścia. Żaden zapis użytkownika nie został zmieniony przez aktualizację.

Sterowanie: gałka/krzyżak wybór; X ptak, potem cel i X; kółko anulowanie/powrót;
trójkąt chili na podświetlonym ptaku; X następna część komiksu, R1 pominięcie
komiksu / przełączenie szybkości sceny. -job-worker-count 1 zachowane.
Nowe sterowanie i finalne poprawki wymagają obserwacji PS4 przez użytkownika.
Wciąż niezaliczone sprzętowo: pełna walka z tym sterowaniem, zapis/ponowny start,
offline i pauza/wznowienie. Sam transfer nie jest dowodem działania gry.

## Aktualizacja 24 listopada — finalny build gotowy

Dostęp FTP, WMI i zatwierdzanie require_escalated ponownie sprawdzone: działają.
Poprzednia odmowa uruchomienia końcowego buildu wynikała z limitu kontroli
zatwierdzeń, nie z oceny niebezpieczeństwa działania; ta blokada już ustąpiła.

Pozytywny test chili PC ZALICZONY: Reports/PC-console-chili-fixed.log zawiera
User activated rage skill: bird_red_cinematic oraz [EpicConsole] Chili action
accepted; obraz Reports/console-controls-chili.png. Zamknięto grę testową i
zresetowano node_repl, usuwając przechwytywanie. Zwycięski profil labu przywrócono,
próbę chili zarchiwizowano w Artifacts/pc-console-chili-fixed-save.

Dodatkowo naprawiono blokadę X/R1 po anulowaniu popupu wyjścia w komiksie.
Regresja czerwona: Reports/cutscene-console-exit-red.log. Po poprawce 11/11
przypadków zielonych: Reports/cutscene-console-exit-green.log. Końcowy pełny build
Unity 2021.3.6f1 zaliczony: Reports/build-WindowsLab-console-controls.json.
31/31 aktualnych adaptacji porównano z hashami referencji i manifestu.

Ostatnie poprawki chili i anulowania popupu NIE SĄ JESZCZE na PS4. Oczekiwane
potwierdzenie użytkownika, że Orbis-Win jest nadal zamknięty; potem wykonać pull,
nowe archiwum zapisu/manifestu, stage pełnego buildu z zachowaniem users/.reg,
walidację, zwykły push bez force/delete i odczyt SHA zmienionych plików oraz
zapisów. Konsola dotąd ma pierwszą wersję konsolowego sterowania z nadmiernym
warunkiem chili: Reports/ps4-console-controls-verified.json.

## Sterowanie konsolowe — bieżąca kontynuacja 23 listopada

Użytkownik wyjechał na pewien czas i zlecił samodzielną naprawę błędów oraz
zastąpienie kursora wyborem postaci/poziomów gałką. Orbis-Win został przez niego
zamknięty przed aktualizacją. Nowy tryb -epic-console: lewa gałka/krzyżak wybiera
obiekt, X wybiera ptaka i następnie cel, kółko anuluje, R1 przyspiesza sceny lub
pomija komiks, X także przechodzi komiks. Trójkąt uruchamia chili na podświetlonym
ptaku. Źródło referencyjne i zapis EpicPC pozostają nietknięte.

Naprawiono błędne zgłaszanie zmiany niezmiennych danych offline, które przy każdym
wejściu na mapę powodowało popup restartu. Test regresyjny był czerwony, potem
10/10 LocalAssetsTests. Naprawiono również null UniqueSpecialShopOffers z logu PS4.
PC: sterowaniem klawiszowym odpowiadającym profilowi pada ukończono zwykłą walkę
SouthBeach_01, użyto obrony, ataków i anulowania, odebrano nagrodę (3 gwiazdki),
wrócono na mapę i wybrano kolejny poziom kierunkiem z przesunięciem kamery.
Reports/PC-console-controls-chili.log i console-controls-map.png.

Pierwsza aktualizacja tej wersji już na PS4: 3 zmienione pliki, profil, 0 usunięć.
Odczyt SHA-256 nowych plików, profilu, 8 plików użytkownika i tabeli dowiązań
zaliczony: Reports/ps4-console-controls-verified.json. Archiwum zapisu:
Artifacts/ps4-save-before-console-controls.tar.gz (SHA 27fc94ca...d91648).
UWAGA: dodatkowy test chili wykrył nadmierny warunek PortCanAct: samouczek blokuje
zwykły drag, ale musi pozwalać na chili. Poprawka tego warunku zbudowana w Unity,
trwa ponowny pozytywny test PC. Jeszcze NIE wysłano tej ostatniej poprawki na PS4.
Aktualny player Game/Builds/WindowsLab jest nowszy od konsoli. Nie twierdzić, że
chili przeszło test, dopóki log nie zawiera Chili action accepted po Space.

Profil docelowy Artifacts/epic-port-lab-console.profile, SHA
6fcf089bf4dbf87a476f8e07ebaee5d0e1e53effb3ff3d1915d34a1d96fe50bb,
przeszedł parser przypiętego upstreamu (także gałka/Enter/Tab/Space).
Pełny build: Reports/build-WindowsLab-console-controls.json. Testy focus 14,
mostka 14, storage 8 i cutscene obecnie 10 przypadków. Reference integrity:
28882 pliki, 31 planowanych adaptacji, 0 nieplanowanych zmian; po korekcie chili
31/31 bieżących hashy źródła i adaptacji także porównano z manifestem.

PC gry zamykać po dokładnym PID z Reports/pc-console-test.pid; po każdej sesji
podglądu wykonywać node_repl js_reset, by usunąć żółtą obwódkę. Zapis zwycięskiego
testu PC zachowany w Artifacts/pc-console-controls-first-win. Trwa nowa czysta
próba chili. Użytkownik będzie sam obserwował ostateczny wynik PS4 na telewizorze.
Nowe sterowanie, zapis/odczyt, offline oraz pauza/wznowienie na PS4 nadal wymagają
sprzętowego potwierdzenia. Znany błąd startowej animacji Idle w SmoothMoves nadal
w logu; nie udawać, że naprawiono wszystkie możliwe błędy. W trybie konsolowym
ukryto tylko okno konsoli deweloperskiej Unity, log plikowy zachowuje błędy.

## Najnowszy test: blokada sterowania w komiksie

Użytkownik potwierdził, że komiks się wyświetla, ale nie można kliknąć dalej
padem. Nie zaliczono pierwszej walki na PS4. Player.log w
Reports/ps4-comic-input-block.log potwierdza zakończone ładowanie ComicCutscene_01.
23 listopada o 19:48 UTC wdrożono wyłącznie próbny profil sterowania:
mode=keyboard, lewa gałka=mysz (800 px/s), X=lewy przycisk myszy,
kółko/Options=Escape. Pozostałe ustawienia, w tym -job-worker-count 1, zachowano.
Parser przypiętego upstreamu zaliczony z assertami mapowania. Profil odczytano
ponownie z PS4 i porównano bajtowo; SHA-256:
07d1cbfc77c55e8ee5db8378f604a0b0b6d5a2c7c53e0239c9610de5dcc02480.
Raport: Reports/ps4-mouse-profile-verified.json. Poprzedni profil zachowano w
Artifacts/ps4-profile-before-mouse.profile (SHA fded91dd...46d8c).
Gra i zapisy bez zmian. Użytkownik ma zamknąć/otworzyć Orbis-Win i sprawdzić
przesuwanie kursora oraz kliknięcie dalej; wynik oczekiwany. Nie traktować
walidacji parsera jako dowodu działania sterowania na konsoli.
Lokalna biblioteka w kontenerze nadal ma poprzedni profil job-one; po zaliczeniu
próby ujednolicić profil przed kolejnym push. Nie wykonywać pełnego push bez
pull zmienionych zapisów.

23 listopada: użytkownik potwierdził naprawienie czarnego ekranu po aktualizacji
obsługi filmu. Kolejny etap to pełna pierwsza walka padem, zapis/odczyt i
wznowienie na PS4. Wyniki tych etapów nadal oczekiwane; cel nie jest ukończony.

## Najnowszy wynik — 23 listopada 2026

**Nowy wynik sprzętowy:** `-job-worker-count 1` usuwa początkową blokadę startu;
użytkownik potwierdził obraz ładowania i dźwięk na PS4. Następny czarny ekran
wynika z odrzucenia MP4 intro przez Wine (WindowsVideoMedia 0xc00d36c4).
Próby single-thread graphics i wyłączenia debuggera nie pomogły i zostały cofnięte.
Rozszerzono istniejący fallback do ComicCutscene_01 na błąd dekodera; 6/6 testów,
nowy pełny build Unity zaliczony. Poprawka jeszcze nie wdrożona/testowana na PS4;
trwa zabezpieczanie zapisu z konsoli przed aktualizacją. Szczegóły i bieżący profil:
najnowsza sekcja docs/HANDOFF.md. Pierwsza walka padem i zapis/wznowienie pozostają
niepotwierdzone na PS4.

Aktualizacja: poprawka wideo jest już na PS4. Nowy build i lokalna walidacja
zaliczone, przesłano tylko trzy zmienione pliki i potwierdzono ich SHA-256,
profil oraz dowiązania. Zapis konsoli pobrany i zarchiwizowany, dane użytkownika
pozostały niezmienione. Wynik nowego testu komiksowego fallbacku oczekiwany.
Reports/ps4-video-fallback-verified.json zawiera dokładne hashe i zakres dowodu.

Transfer i pełny odczyt SHA-256 z PS4 zakończone: 2606 plików,
1 935 339 470 bajtów, zgodny profil i tabela dowiązań; bez kasowania plików.
Reports/ps4-epic-deployment.json, ps4-full-prefix-readback.json,
ps4-prefix-link-tables.json. Pliki Epic są prywatnie wdrożone. Oczekujemy na
potwierdzenie startu przez użytkownika na TV; nie ma jeszcze testu gry na PS4,
pierwszej walki padem ani testu zapisu/wznowienia na konsoli.

Wine 11.17 i biblioteka CPU zostały zbudowane; świeży, rzeczywiście zainicjalizowany
prefiks z DXVK i pełnym playerem przeszedł walidację lokalną (792 pliki playera
zgodne hashami). Trwa prywatny transfer przez upstream pw_prefix.py bez force/delete;
log Reports/ps4-prefix-push.log. Odczyt SHA-256 z konsoli i test Epic na PS4 jeszcze
przed nami. Dokładne polecenie wznowienia i warunki weryfikacji: docs/HANDOFF.md.

Ponowny build po poprawce intra także zaliczony, tym razem launcher Status=built.
Raport: Reports/build-WindowsLab-intro-fix.json. Test wizualny PC potwierdził
przejście do walki i mapy; użytkownik potwierdził dźwięk i zakończenie pierwszej
walki bez blokady. Błąd intra nie wrócił, pozostaje ostrzeżenie animacji [Idle].
10/10 testów launchera w PowerShell 7 i 5.1, 6/6 PreparationGuard, 3/3 testów
przejścia intra. Nie jest to test Epic na PS4; prefiks Wine nadal w przygotowaniu.

Pełny player WindowsLab został zbudowany: Unity 2021.3.6f1, 239 scen,
BuildReport Succeeded, 1 572 534 634 bajty. Poprawiono błędną ocenę świeżości
raportu w launcherze (mieszanie UTC i czasu lokalnego w PS7), 10/10 kontroli.
Pierwszy test PC wykazał błąd w przejściu z intra (czarny ekran/NullReference).
Poprawka przez Prepare-Port ma 3/3 regresje; trwa ponowny build i wymaga testu.
Teraz 30 adaptacji. Nie stwierdzono jeszcze udanej pierwszej walki.

Przypięty runtime orbis-win v0.0.9 przesłano na PS4 z weryfikacją pełnego SHA-256.
Użytkownik potwierdził instalację i otwarcie launchera; log sprzętowy potwierdza
marker 02.99 i launcher video=ok pad=ok, apps=0. Epic nie został jeszcze przesłany
ani uruchomiony na PS4. Zgodny host Wine nadal się kompiluje w Dockerze.
Pełny bieżący handoff, ścieżki raportów, archiwa buildu i oddzielnego zapisu:
najnowszy wpis docs/HANDOFF.md. Referencja i dotychczasowy profil EpicPC chronione.

## Bieżąca kontynuacja — 23 listopada 2026

Rozszerzone wykonanie zostało zatwierdzone i działa: WMI odczytane, FTP GoldHEN
odpowiada i przyjmuje anonimowe logowanie. Katalogi orbis-win/GLDS10043 zwróciły
550; brak transferów i instalacji. Docker Linux Engine działa po uruchomieniu
Docker Desktop. Dawne blokady dostępu poniżej są historyczne dla tej sesji.
Rzeczywisty import Unity 2021.3.6f1 jest w toku (pierwszy proces został przerwany
przy odświeżeniu narzędzi, drugi korzysta z cache). Build niepotwierdzony;
brak testu desktop, kompletnej gry dla PS4, instalacji i obserwacji sprzętowej.
Dokładne ścieżki logów i przypięte rewizje Wine: najnowszy wpis docs/HANDOFF.md.
Wyniki dostępu: Reports/approved-session-progress.json i ftp-approved-inventory.json.

## Aktywny cel użytkownika: build, instalacja i test na PS4

Cel pozostaje otwarty do uzyskania wszystkich dowodów:
1. Kompletny build Angry Birds Epic z przypiętej referencji, uruchamialny wybraną
   drogą na PS4. Same DLL, player PC, runtime PKG i natywny przykład nie spełniają celu.
2. Prywatna instalacja tego buildu na PS4 użytkownika, z potwierdzoną tożsamością
   przesłanych plików i wynikiem instalacji.
3. Obserwacja na docelowym PS4: start offline, obraz i dźwięk, pełna pierwsza walka
   sterowana padem, zapis/ponowne wczytanie oraz wznowienie. Zachować logi i wynik.

Agent sam wykonuje dostępne kroki i prowadzi pracę do tego celu. Nie zamykać
celu po statycznych testach ani deklarować działania bez obserwacji sprzętowej.
Aktualny stan: BLOCKED, nieukończony. Dowody ograniczeń są w
Reports/private-ps4-release-status.json: problem licencji Unity/WMI w sesji,
WSL E_ACCESSDENIED, brak Docker Linux Engine, zakaz dostępu do gniazda FTP.
Brak Windows Player i kompletnego prefiksu Wine; natywny backend Unity PS4 nieobecny.
Do dalszego wykonania potrzebne środowisko z działającą licencją Unity, hostem
zgodnego Wine i dostępem sieciowym do konsoli. Nie omijać ograniczeń uprawnień,
nie powtarzać identycznych zablokowanych prób bez zmiany warunków i nie udawać
pracy w tle po zakończeniu aktywnej sesji. Referencja i istniejące zapisy chronione.

## Najnowsze ustalenia: prywatne wdrożenie i kompilacja bibliotek

Użytkownik potwierdził prywatną instalację na własnym PS4; bez publicznej publikacji.
Odnaleziono rzeczywisty log wcześniejszej próby użytkownika:
Reports/UnityBuild-WindowsLab-38b3a58f45054ee3b372c995af0f8696.log (około 18:01 UTC).
Potwierdza start/import w Unity 2021.3.6f1 oraz błędy kompilacji pakietów:
Unity Ads 3.7.5: CS0619 ScreenOrientation.Landscape;
Shader Graph 12.1.7: CS1061 Material.rawRenderQueue.
To koryguje historyczne stwierdzenia „nigdy nie wykonano importu”. Import nie
zakończył się sukcesem i nie powstał player.

Przez Prepare-Port usunięto z manifestu Game niewykorzystywane Ads i Shader Graph.
W kodzie/zasobach Assets nie znaleziono odwołań do ich API ani plików shadergraph;
GraphicsSettings używa built-in pipeline. Lock zachowuje wersje pozostałych
pakietów i usuwa nieosiągalne render-pipelines.core oraz searcher.
Nie zmieniono silnika ani referencji. Teraz 29 adaptowanych plików zamiast 27.
6/6 testów PreparationGuard przechodzi, w tym spójność zależności, brak aktualizacji
wersji i ochrona obcych edycji manifestu. Raport: unity-package-compatibility.json.
Nie wykonano ponownego importu po tej poprawce; sesja narzędziowa nadal nie ma
prawidłowego dostępu do WMI/usługi licencji. Nie kasować licencji.

Tools/Test-UnityAssemblyCompile.ps1 użył kompilatora C# dołączonego do Unity2021
i trzech odpowiedzi kompilatora zapisanych przez rzeczywisty import.
Firstpass, Assembly-CSharp i Assembly-CSharp-Editor: każdy exit 0.
Usunięto z kopii odpowiedzi wyłącznie referencje bibliotek należących do usuniętych
pakietów, według ich asmdef; wyjścia i referencje między trzema kompilowanymi
bibliotekami skierowano do osobnego Artifacts/UnityAssemblyCompile-*.
Nie podmieniano cache Unity. Raport: Reports/unity-assembly-compile.json.
To kompilacja C# z ustawieniami edytora, nie import/serializacja zasobów, Windows
Player, test gry ani build PS4. Nie traktować DLL jako gry do uruchomienia.

REA sprawdziło nowe DLL: IL-only, bez wymuszenia 32-bit. Main ma 1560 deklaracji
P/Invoke (1559 RCSSDK, 1 chimera), firstpass ma 0. Nie mylić z wcześniejszym
wynikiem 0 dla 12 dostarczonych DLL pluginów. Osiągalność P/Invoke podczas
rozgrywki offline nie została tu wykonana. Raport: unity-compiled-native-boundaries.json.

Aktualne kontrole środowiska: FTP 192.168.100.212:2121 odrzucone przez uprawnienia
gniazd hosta; WSL E_ACCESSDENIED; brak Docker Desktop Linux Engine. Referencja
nie zawiera gotowego EXE. Standardowy PS4Standard odmawia: brak PS4Support,
standardowego SDK i profilu wejścia potwierdzonego na sprzęcie. Nie ma wdrożenia.
Źródło autora orbis-win potwierdza wymaganie kompletnego prefiksu na zgodnym Wine
przygotowanego na Linuksie: https://github.com/plastikman/orbis-win .
Pobranie dokładnej instrukcji dla v0.0.9 nadal niedostępne (DNS hosta / błąd czytnika).
Nie generować zgadywanego profilu ani atrap prefiksu. Następny rzeczywisty krok:
pełny Unity WindowsLab build w środowisku z działającą licencją, potem host Wine,
prefiks i prywatne wdrożenie przez dostępne połączenie konsoli; osobno test sprzętowy.

## Kontynuacja automatyczna: blokada projektu i WindowsLab

Użytkownik polecił samodzielnie sprawdzać procesy i wykonywać skrypty,
zamiast przekazywać mu kolejne polecenia. Działać autonomicznie w dostępnym
zakresie; zgłaszać faktyczne ograniczenia środowiska bez sugerowania
niepotwierdzonej awarii komputera lub konsoli.

Wcześniej UnityLockfile rzeczywiście odmawiał wyłącznego otwarcia, ale kolejna
próba wyłącznego otwarcia powiodła się. Nie ustalono poprzedniego właściciela.
CIM, tasklist i Restart Manager nie dostarczyły listy właścicieli w tej sesji;
REA/Frida nie działa z powodu brakującego frida_binding.node.
Nie usuwano pliku i nie zatrzymywano żadnego istniejącego procesu.

Naprawiono launcher: sama obecność UnityLockfile nie oznacza otwartego edytora.
Wyłączne otwarcie służy jako kontrola; błąd dostępu nadal blokuje start.
Unity zachowuje własną kontrolę blokady przy starcie. Dwa dodatkowe testy
odróżniają zajęty plik od nieużywanej pozostałości i sprawdzają jej zachowanie.
Łącznie 7/7 testów launchera przechodzi w Windows PowerShell 5.1.
Raport: Reports/unity-lock-diagnosis.json oraz Reports/build-launcher-checks.json.

Samodzielnie ponowiono WindowsLab przez Windows PowerShell 5.1.
Raport tej próby: Reports/build-WindowsLab-autonomous.json; log Unity
UnityBuild-WindowsLab-4eb6f75ff80a43deb74b6013d6de9f5f.log w Reports.
Początkowy log ponownie wskazuje błędy WMI i brak kanału usługi licencji.
Nie utożsamiać uruchomienia procesu ani exit 0 z wykonaniem importu lub buildu.
Nie zmieniano licencji, referencji ani instalacji Unity w projekcie PS3.

Wynik tej próby: Unity wystartowało, po 60 s zgłosiło timeout kanału licencji,
a zapasowy mechanizm odrzucił identyfikację maszyny. Zakończyło się exit 0,
bez importu, potwierdzenia BuildReport i bez EpicPortLab.exe. Launcher zwrócił
niepowodzenie; nie zgłoszono gotowego buildu. Wynik jest ograniczeniem bieżącej
sesji wykonawczej; nie potwierdza braku ważnej licencji w normalnej sesji użytkownika.
Nie wykonano desktop play testu, builda PS4 ani obserwacji sprzętowej.


## Aktualizacja: Unity 2021 znalezione, próba WindowsLab

Wskazany przez użytkownika edytor istnieje:
`C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe`.
Wersja pliku: `2021.3.6f1_7da38d85baf6`; moduł WindowsStandaloneSupport obecny.
Nie zmieniano projektu PS3 ani instalacji edytora.
Poprawiono Build-Port.ps1: dopuszcza dokładną wersję z opcjonalnym hashem rewizji.
Test rzeczywistego edytora odtwarzał odmowę przed poprawką; po poprawce 5/5
kontroli launchera przechodzi, bez uruchamiania Unity przez testy.

Rzeczywista próba WindowsLab uruchomiła Unity, ale zakończyła się przed importem:
błędy WMI, timeout IPC usługi licencji i odrzucenie identyfikatora komputera
przez zapasowy mechanizm licencji. Przyczyny poza ograniczeniami sesji nie
potwierdzono. Nie usuwać ani nie zmieniać licencji użytkownika na tej podstawie.
Unity zwróciło exit 0, ale launcher nie uznał buildu za udany: brak playera
oraz świeżego potwierdzenia BuildReport. Raport: Reports/build-WindowsLab.json;
log wskazany w raporcie. Instalacja: Reports/unity-2021-installation-observed.json.
Nie wykonano importu/kompilacji w Unity, testu gry na PC, builda PS4 ani obserwacji PS4.

Użytkownik przypomniał ponytail, graphify i REA. Instrukcje ponytail oraz graphify
odczytano z podanych przez niego lokalizacji. Graphify query wskazało launcher,
PortBuild i SourceCompileAudit; graf jest historyczny i nie dowodzi bieżącego stanu.
Nie przebudowywano całego grafu. REA statycznie odczytało CoreModule z podanej
instalacji (Reports/unity-2021-rea.json), bez uruchomienia biblioteki.

Następna próba w zwykłym PowerShellu użytkownika (z dostępną usługą licencji):

```powershell
Set-Location -LiteralPath 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT'
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath 'C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe'
```

Jeśli także zwykła sesja zgłosi licencję, sprawdzić jej aktywację w Unity Hub.
Sam błąd sesji narzędziowej nie uzasadnia kasowania istniejącej licencji.
### Kontrola statyczna API Unity 2021

Reports/source-compile-audit-unity2021.json: referencja 2 błędy, Game 0 błędów,
0 nowych błędów. To porównanie Roslyn/.NET 8 z API wskazanego Unity 2021,
bez importu zasobów i bez odtworzenia granic assembly/package Unity.
Pierwszy wynik (13 błędów referencji, 2 w Game) zachowano w raporcie
source-compile-audit-unity2021-initial-probe.json. Dwa błędy Game pochodziły
z brakującego UNITY_5_5_OR_NEWER w audytorze, a nie z potrzebnej zmiany NGUI.
Poprawiono audytor i dodano listę symboli do raportu; nie zmieniano gry.
Ta aktualizacja zastępuje wcześniejsze stwierdzenia o braku zainstalowanego edytora.

## Najnowsza aktualizacja — 22 listopada 2026, 16:49 UTC

Pobrane pliki są już obecne: pakiet orbis-win v0.0.9 i instalator Unity
2021.3.6f1. Ponowna weryfikacja SHA-256 obu plików oraz podpisu Unity (Valid)
zakończyła się powodzeniem. `Config/orbis-win.json`: runtimeDownloaded=true;
compatibilityVerified pozostaje false.
Próba startu instalatora w sesji narzędziowej została zablokowana przed
utworzeniem procesu błędem Windows „Nieprawidłowa relokacja biblioteki DLL
systemu”; nie ustalono przyczyny. Raport: Reports/unity-2021-install.json.
Nie zainstalowano Unity. Użytkownik musi uruchomić instalator w zwykłej sesji
Windows; ścieżka i następne polecenie buildu: docs/ORBIS_WIN_RUN.md.
Ponowne Prepare-Port zakończone powodzeniem: 27 adaptacji, 12 prefabów fontów,
bez zmian referencji. Kontrola WindowsLab: blocked, brak edytora. Walidator
orbis-win akceptuje obecność i hash runtime'u; nadal brak Windows Player,
kompletnego prefiksu i profilu. Nie wykonano importu/kompilacji Unity,
testu gry na PC, builda PS4 ani obserwacji sprzętowej.
Ta aktualizacja zastępuje historyczne stwierdzenia poniżej o braku pobranych
plików; nie zastępuje pozostałych ograniczeń.


Aktualizacja: 22 listopada 2026. **Nie ma jeszcze grywalnego portu PS4 ani pakietu PKG.**

Wybrana przez użytkownika próba: WindowsLab przez orbis-win na PS4, z zachowaniem
Unity 2021.3.6f1. Dodano konfigurację przypiętego runtime'u i lokalną walidację
wejść (6/6 testów syntetycznych). Pobranie repozytorium zatrzymał DNS; brakuje
Windows Player, instalatora runtime'u i kompletnego prefiksu. Nie wykonano Wine
ani instalacji. Szczegóły: `docs/ORBIS_WIN_RUN.md`. Historyczne informacje o
standardowym backendzie Unity poniżej nie oznaczają aktywnej drogi tej próby.

## Cel i źródło

Użytkownik wskazał środowisko homebrew: „HEN 14.00, GoldHEN v2.4b18.14 Coded by
SiSTRo”, konsola `192.168.100.212`, port FTP `2121`. To informacje przekazane przez
użytkownika; nie odczytano wersji firmware ani HEN z urządzenia. Próba połączenia
została zatrzymana przez uprawnienia gniazd sieciowych na hoście sesji.

Jedynym źródłem zachowania gry jest lokalna dekompilacja
`C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp` i jej dostarczone dane. To już
zmodyfikowana baza PC/offline, a nie czysta wersja mobilna. Wymaga edytora
Unity **2021.3.6f1 (7da38d85baf6)**. Nie zmieniono wersji silnika.
Brak dostarczonej licencji na dystrybucję gry i jej dekompilacji. Praca jest lokalna;
pakiet prac zawiera wyłącznie nowe narzędzia, adaptacje i raporty, bez plików gry.
Autorzy oryginału: Rovio / Chimera Entertainment. Projekt nie jest oficjalnym wydaniem.

## Wyniki rozpoznania

| Obszar | Stwierdzony wynik |
|---|---|
| Pliki źródłowe projektu | 28 882, łącznie 1 129 940 123 bajty |
| C# przed adaptacją | 1354 pliki |
| Sceny | 239 zasobów; 242 wpisy w build settings, 3 powtórzenia |
| Lokalne metadane | 41 wpisów, wszystkie wskazane pliki istnieją |
| Assetbundle | 22 puste pliki; 1 ma 155 bajtów. Baza PC pomija ich ładowanie w `GenericAssetProvider` i korzysta z Resources; kompletność providerów wymaga testów |
| Dane balansu | 54 tabele gry + 5 tabel wydarzeń, łącznie 15 227 rekordów |
| Przykładowe tabele | 687 umiejętności, 47 wpisów ptaków, 471 wpisów świń |
| Schemat danych | Wszystkie 59 tabel odczytane dostarczonym `ABHModelSerializer`; brak nierozwiązanych typów |
| Zapis PC | `StorageUnityImpl`: temp/flush/replace per klucz pod `persistentDataPath/prefs`, invariant float i odczyt starszych przecinków, fallback do PlayerPrefs; osobna tożsamość labu także w edytorze; brak implementacji zapisu PS4 |
| Usługi | Baza ma implementacje null/offline m.in. zakupów, reklam, tożsamości i zdalnego zapisu; lokalne assets |
| Importy natywne | Deklaracje `RCSSDK` i `chimera` w runtime; `FreeType`/`kernel32` w kodzie edytora. Sama deklaracja nie dowodzi aktywnego wywołania; ścieżki wymagają prześledzenia |
| Zainstalowany edytor | Unity 6000.6.9f1, moduły Windows i WebGL |
| Narzędzia PS4 | OpenOrbis z archiwum użytkownika jest rozpakowane i skonfigurowane; clang/LLD 22 z instalacji Unity przechodzą test kompilacji/linkowania. Nadal brak Unity PS4 support/SDK Sony i backendu silnika dla homebrew |

## Zweryfikowane mapowanie umiejętności

Wartości odczytano przez refleksję z DLL dostarczonych z tą wersją, bez przepisywania z pamięci.

| Wartość | `SkillTargetTypes` | `SkillEffectTypes` |
|---|---|---|
| 0 | brak wpisu | None |
| 1 | Attack | Blessing |
| 2 | Support | Curse |
| 3 | Passive | Passive |
| 4 | Environmental | Environmental |
| 5 | SetPassive | SetPassive |
| 6 | SetHit | SetHit |

Opis binarnej listy hashy od użytkownika pozostaje notatką, nie gotowym schematem.
Nie znaleziono/wskazano osobnego pliku tej listy do weryfikacji. Nie założono
jednobajtowych długości: ProtoBuf używa varintów. Zapis „20 bajtów MD5” wymaga
sprawdzenia na próbce; MD5 ma 16 bajtów, a 32 znaki hex można zapisać jako 0x20.
Nie zaimplementowano parsera na podstawie niepotwierdzonych długości.

## Audyt lokalizacji i naprawa 22 listopada

Wszystkie 11 plików `Assets/Resources/Loca` odczytano poprawnie: po 5603 wpisy.
Siedem poprawnych plików live ma po 5662 wpisy. Cztery pliki live zgłaszają
`OverflowException` w oryginalnej dekompilacji przed naprawą, przy odczycie
dostarczonym serializerem na .NET 8:

- `live_Chinese__Simplified_.bytes`
- `live_Chinese__Traditional_.bytes`
- `live_Japanese.bytes`
- `live_Korean.bytes`

Nie zastępowano ich automatycznie starszymi plikami Resources: różnią się zakresem
tekstu. Zidentyfikowano nieprawidłowe długości UTF-8/podwiadomości ProtoBuf.
W kopii `Game` naprawiono wyłącznie ramki, zachowując wszystkie klucze, kolejność
i oryginalne bajty tekstów. Każdy z czterech plików zawiera komplet 5662 wpisów.

| Język | Naprawione długości tekstów | Naprawione długości wpisów |
|---|---:|---:|
| Chiński uproszczony | 1311 | 1311 |
| Chiński tradycyjny | 1311 | 1311 |
| Japoński | 1311 | 1311 |
| Koreański | 1294 | 1294 |

`Tools/Repair-LocalizationFraming.py` jest wywoływane przez `Prepare-Port`.
Wymaga jednoznacznych kluczy z tej samej angielskiej lokalizacji live, odrzuca
brakujące/duplikowane kotwice i niepoprawny UTF-8 oraz odmawia nadpisania innych
edycji. Waliduje wszystkie cztery cele przed zapisem, a pliki wymienia atomowo.
Niezależny odczyt oryginalnym `ABHModelSerializer` potwierdził po 5662 wpisy
i identyczne hashe kluczy/tekstów odzyskanych ze źródła. Wszystkie 22 sprawdzane
lokalizacje teraz przechodzą audyt; 59 tabel balansu i 18 innych plików pozostało
identycznych. Pięć testów naprawy i 15 testów wejścia przechodzi.

Oryginalna dekompilacja i jej wadliwe pliki pozostają nienaruszone. Przed naprawą
raport zachowano w `Reports/data-audit-before-framing-repair.json`; wynik i dowód
zachowania treści w `localization-repair.json`, `localization-crosscheck.json`
i `localization-regression.json`. Nie testowano jeszcze tych danych w uruchomionym
Unity ani na konsoli. Dwa pliki
`*LocaBalancingData` i `dev_German` nie należą do tego testu lokalizacji.

## Macierz adaptacji

| System | Pliki odniesienia | Zmiana | Stan dowodów |
|---|---|---|---|
| Wejście | TouchInputHandler, UICamera i 8 bezpośrednich czytników myszy | Wspólna próbka pozycji, przytrzymania, naciśnięcia, zwolnienia i zoomu | Zaimplementowane; testy rdzenia i porównanie kompilacji statycznej; bez uruchomienia gry |
| Nawigacja wstecz | AndroidBackButtonMgr | Podpięcie do istniejącego rejestru BackButton; anulowanie przeciągania ma pierwszeństwo | Zaimplementowane; wymaga próby UI |
| Przerwanie gestu | CharacterControllerBattleGround, ConsumableBattleButtonController, RageMeterController | Anulowany gest korzysta z istniejącej ścieżki nietrafienia/cleanup, nie wybiera celu; NGUI nie emituje click/drop | Zaimplementowane; bez testu sceny walki |
| Rdzeń kursora | nowe PointerState, PortInput, PortInputDriver | Martwa strefa, ograniczenie pozycji, czas niezależny od timeScale, ponowne uzbrojenie po neutralnym wejściu | 15 testów rdzenia zaliczone |
| Odłączenie pada | PortInput | Odczyt stanu połączenia co klatkę podczas sterowania; anulowanie gestu i blokada potwierdzenia przy podłączeniu z przytrzymanym przyciskiem | 12 testów faktycznego mostka z granicą Unity; bez pada fizycznego |
| Budowanie | nowy PortBuild | Lab Windows z osobnym katalogiem zapisu; deduplikacja scen; kontrolowany development build PS4 dla standardowej ścieżki Unity | Nowe C# przechodzi kontrolę API; nie wykonano builda Unity |
| Błędy bazy | BattleResultWon, NGUITools, SalesManagerService | Usunięty SerializeField z eventu; poprawny namespace Profiler; użycie istniejącego GetTimestamp zamiast nieistniejącego DateTime.TotalSeconds() | Porównanie diagnostyk usuwa 12 błędów; brak testu gry |
| Dane i balans | oryginalne DLL i pliki bytes | Narzędzie odczytu, liczenia i SHA-256; nie zmienia danych | Test rzeczywistych 59 tabel zaliczony |
| Zapis i reset PC | StorageUnityImpl, LocalSaveFiles, ProjectSettings | Zapis do pliku tymczasowego, flush i wymiana; liczby niezależne od kultury, reset niepustego katalogu bez rekurencyjnego kasowania; izolacja profilu edytora | 8/8 testów faktycznej implementacji na .NET 8; brak Unity/PS4 |
| Profil i pauza/wznowienie | ProfileStringSerializedImpl, AppResumeService | Aktualizacja metadanych przed serializacją, przywrócenie trzech pól po błędzie zapisu; lokalny zapis przed pauzą/sync, retry przy wznowieniu; jeden snapshot i cleanup blokady crona | 17/17 sprawdzeń z faktycznymi serializerami i plikami; 15 niepowodzeń dla kodu referencyjnego; bez pauzy konsoli |
| Lokalny pipeline zasobów | AssetsServiceLocalImpl, AssetInfoExtensions | Propagacja błędu metadanych, zakończenie pustego batcha, inicjalizacja interfejsu i kontynuacja offline; poprawne lokalne ścieżki/URI | 10/10 testów faktycznego providera/cache/loadera z granicą Unity; brak scen |
| Wybór lokalizacji | ABHLocaService | Koniec wymuszania angielskiego dla CJK; wartości chińskie Unity i kultura UI poza Androidem | Faktyczny serwis i loadery: 22/22 sprawdzenia, w tym wszystkie 11 plików live po 5662 wpisy |
| Fonty CJK | FontInitializer, Prepare-FontResources.py | Zachowanie referencji przy zmianie języka; 12 wariantów Resources ze źródłowych prefabów lite i pełnych TTF | 4/4 testy generatora i powiązań ze sceną; bez importu Unity i renderowania |
| Mapowanie PS4 | brak profilu hardware | Profil wymagany przed standardowym buildem PS4; domyślne mapowanie jest tylko próbne dla PC | Brak walidacji DualShocka |
| Zapisy/użytkownik PS4 | StorageUnityImpl / usługi platformowe | Brak implementacji konsolowej | Do wykonania |
| Backend homebrew | Unity + środowisko GoldHEN | Nie ma ustalonej ścieżki silnika | Blokada architektoniczna |

## Testy wykonane i ich granice

1. `dotnet run --project Tests/PointerTests`: **15/15** sprawdzeń. Naciśnięcie,
   przytrzymanie, jednokrotne zwolnienie, utrata fokusu, powrót z nadal wciśniętym
   przyciskiem, anulowanie, dryf, prędkość po przekątnej, 30/60 fps, granice ekranu.
2. `Tests/UnityApiCompile`: nowe pliki runtime/editor kompilują się bez błędów
   i ostrzeżeń z zainstalowanymi API Unity 6000. Sprawdzono także gałąź `UNITY_PS4`.
   **To nie jest kompilacja gry ani build PS4.**
3. `Tools/SourceCompileAudit`: baza ma **52** diagnostyki błędów z API Unity 6000;
   adaptacja ma **40**, bez nowych błędów względem bazy. Pozostaje 36 błędów
   przestarzałych API Unity 6000 oraz 4 różnice PhysicMaterial/PhysicsMaterial.
   Te błędy nie dowodzą niezgodności z Unity 2021; nie naprawiano ich przez migrację silnika.
4. `Tools/EpicDataAudit`: po naprawie 59/59 tabel i 22/22 lokalizacje odczytane;
   kod zakończenia 0. Dla czterech naprawionych plików zgodność tekstów potwierdzona
   porównaniem SHA-256 z niezależnego odczytu oryginalnym serializerem.
5. `Tools/Invoke-Preflight`: po dodaniu OpenOrbis natywne narzędzia są wykrywane;
   wynik nadal **BLOCKED** z jedną aktywną blokadą ścieżki homebrew: backend Unity.
   Braki standardowej ścieżki Unity są raportowane osobno w `UnityToolchainBlockers`.
6. `Tools/Test-Console`: dostęp do gniazda zablokowany przez uprawnienia hosta;
   brak bannera FTP, logowania, listowania plików, transferów czy instalacji.
7. `Tools/Verify-Reference`: porównuje SHA-256 wszystkich plików kopii z wejściem
   oraz manifestem 27 planowanych adaptacji. **28 882 pliki porównane, 27 planowanych
   zmian, 0 nieplanowanych zmian - weryfikacja zaliczona.** Sprawdza również
   12 nowych prefabów fontów oraz ich meta. Wynik w `Reports/reference-integrity.json`.
   Ponowne przygotowanie nie zmienia manifestu ani raportu naprawy. Wszystkie
   hashe 27 adaptacji, nakładki i wariantów fontów są zgodne (`Reports/prepare-idempotence.json`).
8. `Tools/Test-OpenOrbis`: **kompilacja i linkowanie zaliczone**. C++17 z nagłówkiem
   `orbis/Pad.h`, libc++, libc i CRT daje ELF64 x86-64 przy użyciu clang/LLD
   22.0.0git. Linkowany import: `libkernel.so`. Brak błędów i ostrzeżeń w końcowym
   przebiegu. Pierwsza próba wykazała brak deklaracji nanosleep w ścisłym C++17;
   dodanie `_POSIX_C_SOURCE=200809L` udostępniło API POSIX w nagłówkach musl.
   Nie zmieniano nagłówków/bibliotek SDK, nie uruchamiano próbki ani nie tworzono PKG.
9. `Tests/LocalizationFraming/test_repair.py`: **5/5**; obejmuje odzysk długości
   wielobajtowych, powtarzalność, odrzucanie błędów i ochronę edycji. Weryfikuje też
   11 rzeczywistych plików live: 7 poprawnych pozostaje identycznych, 4 odzyskane
   zachowują pełne zestawy kluczy i poprawny UTF-8.
10. `Tests/StorageTests`: **8/8**, w tym awaria kodowania i odmowa wymiany
    zablokowanego pliku zachowują poprzedni zapis, zmiana pl-PL/en-US, starszy
    przecinek, fallback PlayerPrefs, ochrona ścieżek i reset. Te same testy
    przed zmianą miały 5 niepowodzeń. Test używa faktycznego źródła gry,
    oryginalnego interfejsu z DLL oraz atrap ścieżki Unity/PlayerPrefs.
11. `Tests/InputBridgeTests`: **12/12**; odtworzono błąd normalnego zwolnienia
    przy odłączeniu przed kolejnym pollingiem. Faktyczny `PortInput` jest
    wykonywany z kontrolowanymi wartościami Unity; obejmuje też podłączenie
    z przytrzymanym potwierdzeniem, pause/resume i priorytet anulowania.
12. `Tests/LocalAssetsTests`: **10/10**; ten sam zestaw dla referencji daje
    6 błędów. Łączy faktyczny provider, LocalAssets, SkynestMetaDataCache,
    AssetInfoExtensions i oryginalne modele z DLL. Harmonogram Unity, logi
    i utrwalenie indeksu zasobów są zastąpione granicą testową. Pliki są
    syntetycznymi fixture'ami w katalogu tymczasowym. Nie uruchamia scen gry.
13. `Tests/LocalizationFlowTests`: **22/22**. Faktyczny ABHLocaService, oba loadery,
    LocaHelper, kompresja i serializer/model DLL odczytują wszystkie 11 live języków
    po 5662 wpisy; teksty porównywane z każdym właściwym plikiem. Obejmuje wybór
    systemowy, chińskie warianty/regiony i zmianę fontów. Referencyjny kod z tymi
    samymi naprawionymi danymi daje **13 niepowodzeń**; to odrębny test od audytu
    oryginalnych wadliwych ramek. Unity Resources/WWW/język/scheduler i obiekty fontów
    są kontrolowaną granicą testową. Dwa ostrzeżenia o nieużywanych polach pochodzą
    z referencyjnego ABHLocaService.
14. `Tests/FontResources/test_prepare.py`: **4/4**, bez pominięć na tym hoście.
    Powtarzalność 12 wariantów, zachowanie źródła, ochrona edycji i pełne font data,
    oraz rzeczywista scena i klucze używane przez GenericAssetProvider.
15. `Tests/ProfileLifecycleTests`: **17/17**; oryginalny kod profilu i wznowienia
    ma **15 niepowodzeń** przy tym samym przygotowanym storage. Faktyczny manager,
    serializery, modele DLL i tymczasowe pliki; kontrolowane zegary, cron,
    sesje, planowanie usług zdalnych oraz ścieżka Unity. Obejmuje zapis/odczyt
    nowych metadanych, odrzucenie/wyjątek zapisu, uszkodzony/pusty profil,
    brak blokady crona po błędzie serializacji/planowania, deduplikację żądań,
    zapis przed pause sync i ponowienie po odblokowaniu pliku. Dwa ostrzeżenia
    o MD5CryptoServiceProvider są odziedziczone w próbie .NET 8. Nie testuje
    rzeczywistego suspend/resume ani zapisu PS4.
16. `Tests/PreparationGuard/Test-Guard.ps1`: **4/4** na tymczasowym podzbiorze
    referencji. Wykonuje rzeczywisty Prepare-Port: powtarzalność, aktualizacja
    dokładnie zidentyfikowanej poprzedniej adaptacji, odrzucenie i zachowanie
    obcej edycji oraz odrzucenie starego hasha po zmianie referencji.
17. `Tests/ResourceProviders/test_audit.py`: **2/2**, syntetyczne deklaracje YAML
    sprawdzające kolejność kluczy, wielkość liter, memory link, wykluczenia,
    nieprawidłową ścieżkę i jawne raportowanie duplikatów. Pełny audyt rzeczywistej
    kopii: 79 providerów, 2150 rozwiązanych deklaracji, 1 brakujący zasób,
    0 duplikatów kluczy. Nie sprawdza importu, typu ani zależności Unity.

## Profil i stan wznowienia

SaveProfile w bazie zapisywał payload przed zmianą czasu i aktywności. Adaptacja
serializuje po tych zmianach. Odrzucony zapis lub wyjątek przywraca dokładnie
LastSaveTimestamp, ActivityIndicator i ClientVersion; interfejs tagu parsera ma
tylko setter, więc nie deklarujemy rollbacku wszystkich pól. Null i pusty payload
nie nadpisują pliku. LoadCurrentProfile odrzuca null po deserializacji.

AppResumeService zapisuje lokalnie przed synchronizacją przy pauzie, loguje
odmowę/wyjątek i ponawia nieudany zapis przy wznowieniu. Snapshot profilu jest
serializowany raz przed rejestracją blokady crona; wyjątek planowania czyści stan,
a trwające żądanie blokuje nakładające się żądania. Nie zmieniono algorytmu
aktywności ani nie podłączono systemu save data PS4. Próbki profili są syntetyczne,
zapisane w wydzielonym katalogu tymczasowym, bez istniejącego profilu użytkownika.

## Statyczne pokrycie providerów Resources

`Reports/resource-providers.json` sprawdza deklaracje GenericAssetProvider
w scenach i prefabach według faktycznych reguł PC, w tym IBundles dla fontów.
2150 z 2151 deklaracji znajduje plik. Wyjątek to UpgradeChest_Large w providerze
BundlePrefabsAssetProvider sceny Root, klucz
`Prefabs/1_WorldMap/1_Interface/BundlePrefabs/UpgradeChest_Large`. Cała referencja
nie zawiera tak nazwanego pliku; znaleziono 30 innych prefabów skrzyń.
Nie użyto ich jako zamiennika. Brak bezpośredniego wystąpienia nazwy w C# nie
wyklucza wywołania dynamicznego z danych; osiągalność wymaga wykonania gry.
Audyt obejmuje również potencjalnie nieużywane obiekty i nie dowodzi kompletności
wszystkich zależności ani gotowości projektu do importu.

## Przywrócenie wyboru języka i fontów

Baza PC miała dodatkowy bypass w CleanupLanguageName, który po naprawie danych
wciąż zamieniał języki CJK na English. Usunięto go w Game. Osobne wartości Unity
ChineseSimplified/ChineseTraditional wskazują właściwe pliki; legacy Chinese
poza Androidem korzysta z CurrentUICulture, uwzględniając TW/Hant/HK/MO. JNI
pozostaje wyłącznie w gałęzi Android poza edytorem. To nie jest test rzeczywistych
wartości języka zwracanych przez PS4.

FontInitializer czyści teraz aktywne podmiany, zachowując źródłowe referencje
zestawów. Scena ContentLoader zawiera pięć zestawów, które współdzielą siedem
fontów bazowych. Oryginalny provider w trybie FromBundle szuka prefabów przez
Resources/IBundles; brakujące 12 wariantów zostało wygenerowanych pod dokładnie
tymi kluczami. Używają dostarczonych TTF z includeFontData=1. Nie zmieniano scen,
oryginalnych prefabów lite, fontów ani sposobu działania providera.

Źródła, warianty, GUID i SHA-256 są opisane w `Reports/font-resources.json`;
statyczne powiązania z rzeczywistą sceną w `font-resource-links.json`. Warianty
istnieją wyłącznie w Game. Narzędzia i pakiet nie zawierają prefabów, TTF ani tekstów
lokalizacji. Pokrycie glifów, shaping, import Unity, czytelność UI i pamięć fontów
wymagają dalszych testów w silniku i na sprzęcie.

## Zapis i ładowanie offline — dalsza iteracja 22 listopada

Przed zapisem tworzony jest pełny plik tymczasowy w tym samym katalogu. Po flush
istniejący plik jest wymieniany przez `File.Replace`; brak obejścia kasującego
poprzedni zapis. Gwarancje atomowości i trwałości na filesystemie konsoli muszą
zostać sprawdzone dopiero po integracji właściwego PS4 save data. Ta zmiana
dotyczy lokalnej implementacji PC; nie montuje zapisu i nie wybiera użytkownika PS4.

`Game/ProjectSettings/ProjectSettings.asset` używa `PS4PortLab/EpicPortLab`, także
dla przyszłego Play Mode w edytorze. Nie odczytywano ani nie migrowano istniejącego
profilu użytkownika. Faktyczna izolacja w uruchomionym Unity pozostaje do sprawdzenia.

Provider zwraca błąd 2 dla brakujących wpisów metadanych i przekazuje go do wywołującego.
Pusty batch oraz offline `ReloadBalancingIfneeded` kończą callback. Ta ostatnia
kontynuacja jest używana przez `ContentLoader.CheckforRestartApp` i ścieżkę wyników
wydarzeń w `BattleResultWon`; wymaga testu tych ekranów w grze. Sprawdzanie pliku,
MD5 i usuwanie używają rzeczywistej ścieżki lokalnej, dekodując file URI przez `Uri.LocalPath`.
Usunięto obcinanie `file:///`, które traciło początkowy ukośnik POSIX, oraz stały
prefiks `/private` przy kasowaniu. Nie sprawdzano dostępu do `/app0` na konsoli.

Statyczny ślad aktywnych usług jest w `Reports/offline-startup-audit.json`.
Profil offline wybiera zwykły serializer, a flagę deszyfrowania balansu baza
ustawia na false. Nie dodano atrap `chimera` ani RCS. Inspekcja REA biblioteki
komponentów (`managed-storage-boundaries.json`) wykazała IL-only, brak wymuszenia
32-bit i brak P/Invoke. Nie obejmuje to zgodności pozostałych DLL ani silnika.
Dalsza inspekcja wszystkich 12 dostarczonych DLL również wykazała zero deklaracji
P/Invoke w ich metadanych (`Reports/plugin-native-boundaries.json`). Nie usuwa to
importów natywnych w źródłach C# i nie dowodzi zgodności API, AOT ani backendu PS4.
Bezpośrednia próba HEAD oficjalnego instalatora Unity 2021.3.6f1 zakończyła się
błędem DNS; niczego nie pobrano ani nie zainstalowano.

## Dostarczone archiwum OpenOrbis

`C:\Users\brun1\Downloads\toolchain-llvm-18.tar.gz` ma 158 688 666 bajtów.
SHA-256: `3C7CD5BB593CA74FA1C13FD59F3938DC0FC07985167F7275063019E63ABE4526`.
Archiwum zawiera 2882 wpisy, 2595 zwykłych plików i 296 694 477 bajtów danych
po rozpakowaniu. Nie było linków ani ścieżek wychodzących poza katalog docelowy.

SDK znajduje się w `Toolchains/OpenOrbis-llvm18/OpenOrbis/PS4Toolchain`; konfiguracja
lokalizacji SDK i kompilatora jest w `Config/toolchain.json`. Nie modyfikowano
globalnych zmiennych środowiska, instalacji Unity ani źródła gry.

Paczka zawiera nagłówki, biblioteki docelowe, CRT, linker script, przykłady oraz
narzędzia create-fself/create-gp4/LibOrbisPkg dla hostów. Nie ma w niej binariów
clang/LLD ani modułu eksportu Unity. W nagłówkach libc++ widnieje
`_LIBCPP_VERSION=11000`; sama nazwa pliku „llvm-18” nie ustala wersji narzędzi.
Nie ustalono numeru commitu/wydania tej paczki na podstawie checksum wydania.

`libkernel_unity.so` i `libmonosgen.so` są bibliotekami importowymi/stubami.
Odczytane sekcje `.text` mają odpowiednio 52 i 9102 bajty, z powtarzającym się
kodem stubów (pętle `jmp -2`), a nie implementacją silnika Unity/Mono. Ich nazwy
nie rozwiązują brakującego backendu. Nie wykonywano tych plików.

Dowody: `Reports/toolchain-install.json`, `Reports/native-toolchain-check.json`;
zachowano pierwsze niepowodzenie w `Reports/native-toolchain-initial-failure.json`.
SDK i wynikowy ELF są wykluczone z repozytorium i z pakietu narzędzi.

Nie uruchamiano: importu/kompilacji w Unity 2021, gry na PC, builda PS4,
instalacji PKG, testu konsolowego, profilowania pamięci/GPU/CPU ani certyfikacji.
Nie ma podstaw do podania procentu ukończenia całego portu. Cel 1080p/60 fps
na bazowym PS4 jest roboczy i wymaga pomiaru.

## Blokada i następny etap

Dodano `Tools/Build-Port.ps1` z trybem InspectOnly oraz osobnymi celami WindowsLab
i PS4Standard. Zabezpiecza istniejące wyniki, przypięty edytor, moduł i otwarty
projekt, zapisuje powód odmowy i wymaga świeżego potwierdzenia BuildReport.
4/4 testy negatywne launchera przechodzą na tymczasowej kopii ustawień.
Kontrola rzeczywistego projektu nadal odmawia startu: brak edytora, SDK i profilu
wejścia. Nie uruchomiono Unity. Instrukcja lokalna i scenariusz obserwacji sprzętu
są w `CONSOLE_RUN.md`; nie wykonano pakowania, transferu ani instalacji.

Po ocenie kolejnych linków użytkownika preferujemy zachowanie Unity i etap
Unity PS4 → build → pakowanie. [Ocena materiałów](UNITY_FPKG_ROUTE.md) rozróżnia
historyczny poradnik dla 2017.2.0p2 od niepotwierdzonej konfiguracji 2021.3+.
Nie rozpoczęto migracji do starszego Unity ani do innego silnika.

**M0: potwierdzić ścieżkę silnika na PS4 homebrew.** Unity wymaga własnego backendu
platformowego; GoldHEN ani adres FTP go nie dostarczają. OpenOrbis dostarcza
toolchain natywny oparty na clang/lld, nie moduł eksportu tego projektu Unity.
Wniosek projektowy: bez rzeczywistego backendu/runtime'u Unity trzeba osobno
zaplanować przeniesienie zależności Unity, NGUI i SmoothMoves do innego silnika/runtime'u.
Nie ustalono jeszcze zakresu ani kosztu takiej przebudowy.

Jeżeli użytkownik posiada zgodny, legalnie dostępny zestaw Unity PS4, należy wskazać
jego lokalizację, wersję i sposób uruchamiania na docelowej konsoli; potem wykonać
rzeczywisty build/probę na sprzęcie. W przeciwnym razie najpierw potrzebny jest
przetestowany minimalny projekt wybranego otwartego runtime'u na PS4, a następnie
konwersja jednej sceny i jednej pełnej walki. Sam natywny hello-world nie jest portem gry.

Po rozstrzygnięciu M0: odbudować baseline w poprawnym edytorze, sprawdzić startup
offline, sprawdzić naprawione lokalizacje w grze, rozegrać początkową
walkę padem, wdrożyć zapis i wznowienie, dopiero potem profilować pełny przebieg.

## Źródła zewnętrzne

- Użytkownik: [AB-Epic-Deserializer](https://github.com/igtbap/AB-Epic-Deserializer).
  Nie udało się pobrać zawartości: czytnik WWW odmówił dla tego repo, Git nie
  rozwiązał domeny w środowisku sesji. Nie wykonano programu z tego adresu ani
  plików wykonywalnych podanych na Google Drive. Do analizy repo potrzebne jest ZIP
  lub lokalna kopia udostępniona w tej rozmowie.
- [OpenOrbis — README](https://github.com/OpenOrbis/OpenOrbis-PS4-Toolchain): rola
  toolchainu i wymagania clang/lld, `OO_PS4_TOOLCHAIN`.
- [Unity 2021.3 — platform development](https://docs.unity3d.com/2021.3/Documentation/Manual/PlatformSpecific.html):
  obsługa platform zamkniętych przez odpowiednią konfigurację platformy/modułu.
- [GoldHEN](https://github.com/GoldHEN/GoldHEN): projekt środowiska homebrew.
  Nie zweryfikowano kompatybilności wersji zgłoszonej przez użytkownika z firmware konsoli.

Raporty maszynowe i SHA-256 znajdują się w `Reports/`. Dane gry pozostają w kopii
roboczej; pakiet narzędzi nie zawiera oryginalnych bibliotek, scen, tekstur ani tekstów lokalizacji.

## Kontynuacja 22 listopada 2026, 19:36 UTC

Ponownie wykonano Test-Console: uprawnienia gniazda hosta blokują FTP; nie dowodzi
to awarii PS4. Get-CimInstance Win32_OperatingSystem: odmowa dostępu CIM.
Dwa żądania rozszerzonych uprawnień zwróciły `aborted by user`; nie uzyskano
podwyższonego wykonania ani wyników prób poza piaskownicą.
WindowsLab InspectOnly przeszedł. Faktyczna próba Build-Port z przypiętym
Unity 2021.3.6f1 zakończyła się po timeout IPC licencji, błędach WMI i odrzuceniu
identyfikacji maszyny przez fallback. Exit 0 bez playera i potwierdzenia sukcesu
nie jest udanym buildem. Nie kasowano ani nie zmieniano licencji.
Prepare-OrbisWin potwierdził hash runtime, ale brak kompletu playera, prefiksu
i profilu. Brak nowej implementacji; brak zakończonego importu/kompilacji Unity,
testu PC, buildu PS4, instalacji i obserwacji PS4. Referencja i zapisy bez zmian.
Wyniki: Reports/session-access-continuation.json,
Reports/build-WindowsLab-continuation.json, Reports/orbis-win-continuation.json.
## Naprawa diagnostyki i ponowne polaczenie — 22 listopada 2026

Build-Port wywoluje teraz Read-UnityBuildFailure.ps1: WMI, timeout IPC licencji
oraz odrzucenie identyfikacji maszyny sa jawnymi blokadami, nawet przy exit 0.
9/9 testow launchera przeszlo. To naprawa raportowania, nie dostepu do hosta.
Proba Unity zapisana w UnityBuild-WindowsLab-870aa8618ae44915bae9b2fb69dca314.log
zostala przerwana utrata srodowiska; brak koncowego raportu i playera.
Po ponownym polaczeniu CIM nadal odmawia dostepu, a FTP jest blokowane przez
uprawnienia gniazda hosta. Nowa polityka sesji automatycznie odrzuca sandbox
approval i rules; nie ponawiano zadania eskalacji ani takiego samego buildu.
Nie resetowano WMI, nie kasowano licencji, nie zmieniono referencji ani zapisow.
Brak zakonczonego importu, testu PC, buildu PS4, instalacji i obserwacji PS4.
Dokladny stan: Reports/access-repair-status.json.
## Kontrola calej kopii playera — 22 listopada 2026

Prepare-OrbisWin sprawdza teraz kazdy plik wybranego buildu WindowsLab wobec
kopii w prefiksie: obecnosc, rozmiar i SHA-256. Wczesniej porownywano tylko EXE.
Trzy regresje odtworzyly przyjecie brakujacego UnityPlayer.dll, starego
Assembly-CSharp.dll i brakujacego dodatkowego zasobu. Po poprawce 9/9 testow
syntetycznych przechodzi. Realna walidacja pozostaje blocked: brak playera,
prefiksu i profilu. Runtime ma zgodny przypiety hash; nie wykonano instalacji.
Instrukcja glowna autora dostepna przez wyszukiwanie potwierdza koniecznosc
kompletnego prefiksu. Nie uzyskano dokladnego parsera v0.0.9 ani rewizji Wine;
nie generowano zgadywanego profilu. Brak importu Unity, testu PC, buildu PS4
oraz obserwacji sprzetowej. Referencja, zapisy i konsola bez zmian.
Raporty: Reports/orbis-win-payload-change.json,
Reports/orbis-win-checks.json, Reports/orbis-win-full-player-validation.json.

