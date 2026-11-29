# PS4 PORT — kontynuacja

## 24 listopada — prywatny instalator One-PKG zainstalowany; błąd uruchomienia do naprawy

Powstał prywatny pakiet `Artifacts/AngryBirdsEpic-PS4-OnePkg.pkg` (2,143,354,880
bajtów, SHA-256 `B65C54E522CFC9F8CB6E61E8A18B9982C9BD91286C642DC162AE03C0E61B8A9C`).
Zawiera player WindowsLab (792 pliki) i runtime Orbis-Win v0.0.9 jako element
aplikacji. Nie wymaga instalowania osobnej kafelki/aplikacji Orbis-Win. Launcher
XMB uruchamia dołączony runtime, który startuje grę z `/app0/EpicPortLab`.
Transfer do `/data/pkg/AngryBirdsEpic-PS4-OnePkg.pkg` zakończył się; pobranie
zwrotne porównało SHA-256 całego PKG. GoldHEN dodał pakiet do Pobranych, a po
weryfikacji pojawiła się kafelka Angry Birds Epic na XMB. FTP potwierdza pełny
`app.pkg` o tym samym rozmiarze i metadane `ABEP00001`. Próba uruchomienia z XMB
zwróciła `CE-30008-1` („Nie można uruchomić aplikacji”). To potwierdza instalację,
ale nie działanie eboot/bootstrapu. Profil `epic-port-bundled.profile` jest
osobnym plikiem pomocniczym w `/data/prospero-win/profiles/`; jego SHA po
odczycie również jest zgodne. Raporty: `Reports/one-pkg-console-staging.json`,
`Reports/one-pkg-launch-attempt.json`.

To nie jest samowystarczalna instalacja dla czystej konsoli: wykorzystuje już
istniejący pełny Wine prefix `/data/prospero-win/prefixes/epic-port-lab`, który
zawiera dane użytkownika/zapisy i nie został zastąpiony. Pakiet nie jest natywnym
buildem Unity na PS4. Instalacja i pojawienie się kafelki są zaobserwowane na
sprzęcie, lecz start aplikacji nie przeszedł. Nie twierdzić, że bootstrap
`sceSystemServiceLoadExec` lub ścieżka `Z:\\app0` działają. Następna wersja PKG
ma użyć ikony użytkownika `Artifacts/AngryBirdsEpic-PS4-AppIcon.png` (512x512,
SHA-256 `4D54B46C21DDFA79596F8EDC9EC3462364609D644A276487621476CEA1EAD1B1`);
builder wskazuje już ten plik domyślnie. Najpierw naprawić `CE-30008-1`, potem
utworzyć nowy PKG i powtórzyć test sprzętowy.

## 24 listopada — poprawka ofert monet / Elite zbudowana, wysyłka oczekuje na zamknięcie gry

Użytkownik zgłosił, że ceny monet nadal się nie zmieniły, a część klas nie ma
oferty Elite. Audyt danych wykazał, że poprzednia poprawka szukała pakietów
`lucky_coin` w `BuyableShopOfferBalancingData`, chociaż tamte pakiety siedzą w
`PremiumShopOfferBalancingData` i używają fikcyjnego katalogu płatności. Nie
wpływała więc na widoczne oferty sklepu za walutę gry.

Poprawka dodaje trzy zwykłe oferty w `shop_global_premium_soft`: Lucky Coins
x5/x50/x500 kosztują odpowiednio 100/900/8000 złota. Zakup przechodzi przez
`ShopService.BuyShopOffer`, więc pokazana cena i faktycznie pobierana waluta
pochodzą z tej samej oferty. Elite normalizuje widoczność względem właściwego
`HaveBird`/`HaveClass` i `NotHaveClass`, bez zależności od `unlock_skins` ani
promocji. Dwa błędne, sztuczne duplikaty trikstersów są ukryte.

Pełny build WindowsLab na Unity 2021.3.6f1 zaliczony:
`Reports/build-WindowsLab-coin-store-fix.json`. Użytkownik potwierdził
zamknięcie Orbis-Win. Pull zachował 5 nowszych plików PS4, a kopia przed
transferem jest w `Artifacts/ps4-save-before-coin-store-fix-push.tar.gz`
(SHA-256 `2f69a80071bc9da0e97a9b3011a3cad0441137378b2562696266056b6d65bf3d`).
Wysłano 3 pliki gry, bez usunięć/force/trust-size. FTP readback porównał SHA
builda, profilu i 8 plików użytkownika: `Reports/ps4-coin-store-fix-verified.json`.
Gra nie została uruchomiona po tej aktualizacji; ceny i dostępność Elite na
ekranie PS4 wymagają jeszcze testu użytkownika.

## 24 listopada — ceny monet i dostępność skórek Elite przesłane

Przygotowanie portu dodaje ceny pakietów Lucky Coin zgodne z zatwierdzonym
obrazem: 5 → 100, 50 → 900, 500 → 8000. Dla ofert skórek `skin_elite*` w
`shop_global_classes` usunięto wymóg `unlock_skins` i ograniczenie
`HideUnlessOnSale`; oferta staje się widoczna po posiadaniu odpowiadającej
klasy, a warunek zakupu nadal wymaga tej klasy oraz Lucky Coins. Zmiany są
generowane przez `Tools/Prepare-Port.ps1` w kopii `Game`; źródło referencyjne
pozostało niezmienione.

Pełny build WindowsLab na przypiętym Unity 2021.3.6f1: zaliczony
(`Reports/build-WindowsLab-shop-changes-elevated.json`). Pierwsza próba w
izolowanym kontekście nie miała WMI/licencji; druga z zatwierdzonym kontekstem
systemowym zakończyła się ExitCode 0. PreparationGuard: 6/6.

Odczytowe FTP potwierdziło GoldHEN na porcie 2121. Przed wysyłką pobrano
aktualny zapis/rejestry i utworzono `Artifacts/ps4-save-before-shop-changes.tar.gz`
(SHA-256 `0a956534dccbd31c7cebe2c12779891bb864239c2e98f25633020a4ce9fc274e`).
Walidacja playera: 792 pliki, 0 blokad. Push do eksperymentalnego prefiksu
Orbis-Win wysłał 3 pliki, 0 usunięć, bez `--force`, `--delete` i
`--trust-size`. Odczyt SHA przez FTP objął wszystkie 8 różniących się plików,
profil oraz 8 plików zapisu/rejestru; raport
`Reports/ps4-shop-changes-verified.json`. Manifest bez ubytków.
Zbiorczy stan: `Reports/shop-changes-status.json`.

To build Windows, przesłany do prefiksu Orbis-Win, nie natywny build PS4.
Nie zaobserwowano uruchomienia tej wersji ani działania sklepu na PS4; brak
lokalnego podglądu ekranu/pada konsoli. Następne uruchomienie w Orbis-Win jest
potrzebne do potwierdzenia cen i odblokowania Elite w grze. Status synchronizacji
po push: 0 plików oczekujących; `user.reg` bez nowych zmian.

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

## Bieżąca kontynuacja po potwierdzeniu poprawki

23 listopada użytkownik potwierdził „naprawione, kontynuuj dalej” po wdrożeniu
fallbacku filmu do ComicCutscene_01. Poprawka jest na PS4, profil nadal ma
`-job-worker-count 1`. Trwa test pełnej pierwszej walki wyłącznie padem; pytanie
o wynik wysłane użytkownikowi. Potem wymagane zapis/ponowne uruchomienie
i pauza/wznowienie przez menu PS. Nie utożsamiać potwierdzenia poprawki z
zaliczeniem całej walki ani zapisu. Logi nowej sesji zachowano w
Reports/HardwareTrials/video-fallback-confirmed (snapshot wczesnego startu).
Brak aktywnego przechwytywania ekranu PC; po każdym teście resetować podgląd,
żeby usuwać żółtą obwódkę zgodnie z preferencją użytkownika.

## Najnowszy postęp — 23 listopada 2026, pierwszy player i runtime PS4

### Nowsza kontynuacja sprzętowa: worker=1 działa, błąd kodeka intro w naprawie

**Aktualizacja końca tej naprawy: poprawka wideo już wdrożona, retest użytkownika oczekiwany.**
Build Reports/build-WindowsLab-video-fallback.json zaliczony; 6/6 VideoCutsceneTests,
6/6 PreparationGuard. Pull zapisu ostatecznie zakończony exit 0:
Reports/ps4-prefix-pull-before-video-fix-final.log (7 zmienionych z 2610 plików).
Uwaga: .pw-exec-refused NIE był pusty: 69 bajtów, owner=1, mode=0600, RETR=550.
Wstępne hipotezy o MLSD i pustym pliku były błędne. Źródło autora potwierdza,
że to chwilowy raport odmowy uruchomienia procesu, usuwany przez runtime przy
starcie. Zostawiono go nietkniętego; nie zmieniano uprawnień ani nie wymuszano
odczytu. Użyty wrapper: Artifacts/sync-epic-prefix.py — wyklucza wyłącznie ten
znacznik w samym korzeniu tego prefiksu, oryginalna logika upstream bez zmian.
Dwa asserty sprawdzają zakres wykluczenia i zachowanie user.reg. Wcześniejsze
goldhen-*-sync.py usunięto jako niepotrzebne próby diagnostyczne; logi ich
niepowodzeń pozostały w Reports. Używać wyłącznie sync-epic-prefix.py.

Archiwum zapisu i rejestru: Artifacts/ps4-save-before-video-fallback.tar.gz,
SHA-256 2c7119a555181659b9a7a3e9107666bef079a014776d48c6b0e3f76dbdfa7dca.
Nowy player skopiowany do istniejącego prefiksu, lokalny profil ustawiony na
job-one. Pełna lokalna walidacja 792 plików bez blokad:
Reports/orbis-win-video-fallback-validation.json. Upstream push exit 0:
Reports/ps4-video-fallback-push.log — 3 zmienione pliki, 0 usunięć.
Reports/ps4-video-fallback-verified.json: ponowny odczyt SHA-256 nowego
Assembly-CSharp.dll, .pdb i boot.config, profilu oraz tabeli dowiązań zaliczony.
Zachowanie wszystkich danych użytkownika sprawdzone porównaniem manifestów.
Duże niezmienione zasoby nadal mają wcześniej potwierdzone SHA-256.
Po nowej poprawce Verify-Reference także zaliczone: 28 882 pliki, 30 planowanych
adaptacji, 0 nieplanowanych zmian. Referencja i dotychczasowy profil EpicPC bez zmian.

Użytkownik dostał polecenie ponownego startu i pytanie, czy po ładowaniu widać
komiks oraz czy można przejść padem dalej. Może już ponownie uruchamiać grę;
wcześniejsze potwierdzenie zamknięcia nie obowiązuje jako aktualny stan procesu.
Po odpowiedzi zebrać nowe logi do oddzielnego katalogu próby, wybierając sesje
po nagłówku time= (pierścień 0..7). Jeśli komiks/sterowanie działają, przetestować
pełną pierwszą walkę padem, zapis, ponowne otwarcie oraz pauzę/wznowienie.

Stan poniższych starszych akapitów o braku startu zastępują te fakty:
- Pierwotny start i wariant `-force-gfx-direct` zatrzymywały się po Mono reload,
  0 klatek. Wyłączenie `player-connection-debug` także nie pomogło (Debug=0 w logu).
  Boot przywrócono dokładnie do oryginału: SHA-256
  d1ff3e1135a343d7994b373722e3541c4d2d1f09657bd20164111863466a90a0.
- **`-job-worker-count 1` pozwoliło rzeczywiście uruchomić grę na PS4**:
  użytkownik potwierdził ekran ładowania i dźwięk; potem czarny ekran.
  Pozostałe ustawienia są pierwotne. Aktualny profil na konsoli ma hash
  fded91dded6392872bc5023014af0c000ed86c2e1d5f93b0a2b17b3cede46d8c;
  lokalny kandydat: Artifacts/epic-port-lab-job-one.profile. Zachować ten parametr.
- Logi: Reports/HardwareTrials/job-one/Player.log i session-*.log. Przyczyna
  czarnego ekranu jest konkretna: WindowsVideoMedia 0xc00d36c4,
  Unsupported bytestream type przy live_videoclipintro.mp4. To nie brak pliku:
  plik wcześniej odczytano z konsoli i zweryfikowano SHA-256.
- W oryginalnej scenie VideoCutscene_01 m_FallbackSceneTitle=ComicCutscene_01.
  Prepare-Port rozszerza istniejący fallback także na VideoPlayer.errorReceived,
  zatrzymuje wadliwy film, pilnuje jednego przejścia i kończy oczekującą coroutine
  bez pomijania komiksu. Normalne ukończenie filmu pozostaje zachowane.
  Tests/VideoCutsceneTests: 6/6 (dwie nowe regresje najpierw zawiodły).
  Nowy pełny build: Reports/build-WindowsLab-video-fallback.json, Status=built,
  239 scen, 1 572 535 321 bajtów. Stary build zachowano w
  Artifacts/WindowsLab-before-video-fallback. Test sprzętowy poprawki jeszcze nie wykonany.
- **Użytkownik potwierdził zamknięcie Orbis-Win; trzymać zamknięty do aktualizacji.**
  Przed kopiowaniem nowego playera zabezpieczamy zmiany/zapis konsoli przez pull
  do /opt/epic-library. Zwykły upstream pull zawiódł na pustym pliku
  .pw-exec-refused: RETR zwraca 550. Listowanie MLSD działa (wcześniejsza
  hipoteza o problemie listowania odrzucona). W toku pull przez
  Artifacts/goldhen-empty-aware-sync.py, log
  Reports/ps4-prefix-pull-before-video-fix-empty-aware.log. To ten sam upstream
  z obsługą pustego pliku tylko gdy SIZE=0; nie pomija niepustych/niedostępnych
  plików. Cztery kontrolowane przypadki sprawdzane przez assert przed połączeniem.
  Artifacts/goldhen-prefix-sync.py był niepotrzebną próbą adaptera LIST — nie używać.
- Po udanym pull: zachować kopię manifestu i pobranego zapisu, skopiować nowy
  player do istniejącego prefiksu (bez kasowania użytkownika/prefs), ustawić lokalny
  profil na wariant job-one, wykonać pełną lokalną walidację oraz upstream push
  bez force/delete. Zweryfikować SHA-256 zmienionych plików i profil; nie trzeba
  ponownie pobierać niezmienionych 1.8 GiB już zweryfikowanych wcześniej.
  Nie nadpisywać postępu konsoli pustym prefiksem.
- Logi runtime'u są pierścieniem **session-0..7.log**. Najnowszy wybierać po
  `time=` w nagłówku, nie po największym numerze. Zapisywać do osobnego katalogu
  próby przed kolejnym restartem. No-debug: Reports/HardwareTrials/no-debug.
  Nazwa renderera „PS5” w logu jest etykietą runtime'u, nie identyfikacją konsoli.

Cel nadal nieukończony: po aktualizacji potwierdzić komiks/start rozgrywki,
pierwszą pełną walkę padem, zapis/odczyt i wznowienie na PS4. Obraz i dźwięk
na PS4 już zaobserwowane przez użytkownika; sama walka jeszcze nie.

**Najnowszy stan: pliki Epic wdrożone i zweryfikowane, oczekiwanie na start PS4.**
Upstream push zakończył się exit 0: 2606/2606 plików, 1 935 339 470 bajtów,
bez --force/--delete/--trust-size, 0 usunięć. Pełny odczyt kontrolny zakończony
exit 0: Reports/ps4-full-prefix-readback.json, status
all-manifest-files-and-profile-sha256-verified. Zgodne SHA-256 wszystkich
2606 plików manifestu i profilu (82d497bb7dd0661cc15dea40d25c6d9bdd252070d2894fb54dd2ae306bad8d08).
Także obie ścieżki w jednej tabeli dowiązań zweryfikowane:
Reports/ps4-prefix-link-tables.json. Reports/ps4-epic-deployment.json opisuje wynik.
Przed startem gry w logach konsoli były session-0.log i session-1.log.
Użytkownik dostał pytanie: zamknąć/ponownie otworzyć Orbis-Win, wybrać
Angry Birds Epic - private port lab, potwierdzić obraz i dźwięk lub błąd.
Nie uzyskano jeszcze odpowiedzi ani obserwacji uruchomionego Epic na PS4.
Następnie zebrać nowe logi, przetestować pierwszą walkę padem, zapis/odczyt
i wznowienie. Nie zastępować tych brakujących obserwacji zaliczonym transferem.

Aktualizacja etapu Wine/transferu (23 listopada): Wine 11.17 zostało
rzeczywiście zbudowane i uruchomione, wowprospero.dll także gotowe. Raport:
Reports/host-wine-build.json (commity, stamp i SHA-256 DLL). Wykonano
Artifacts/prepare-epic-prefix.sh: rzeczywisty wineboot, użytkownik prospero,
rejestr i obie architektury ntdll, DXVK x64, pełny player i profil. Skrypt exit 0.
Reports/orbis-win-complete-prefix-validation.json: brak blokad, x86_64,
wszystkie 792 pliki wybranego playera zgodne. To lokalna walidacja, nie gra na PS4.

**W toku: upstreamowy push** z kontenera epic-wine-lab, /opt/prospero-win:
pw_prefix.py push epic-port-lab --library /opt/epic-library
--host 192.168.100.212 --port 2121
--cpu-dll /opt/prospero-win/.deps/wine-host/build/dlls/wowprospero/x86_64-windows/wowprospero.dll
Log: Reports/ps4-prefix-push.log. Bez --force, --delete, --trust-size.
Prefiks ma około 1.9 GiB/2605 plików, postęp zapisywany w
/opt/epic-library/.pw/epic-port-lab.json. Nie uruchamiać równoległego push.
Po ewentualnym przerwaniu najpierw sprawdzić aktywne wykonanie i log; ten sam
upstreamowy push można wznowić po zatrzymaniu poprzedniego, bez omijania ochrony.

**Dopiero po exit 0 push** uruchomić w tym samym kontenerze:
python3 /workspace/Artifacts/verify-console-prefix.py
Skrypt sprawdza kompletny manifest prefiksu i związanie z wybranymi 792 plikami,
odczytuje wszystkie pliki manifestu przez FTP, porównuje SHA-256 i profil.
Raport: Reports/ps4-full-prefix-readback.json. Składnia sprawdzona; rzeczywisty
odczyt kontrolny jeszcze nie wykonany. Nie prosić o start Epic przed ukończeniem
transferu i weryfikacji. Następnie użytkownik obserwuje TV: ponownie otworzyć
launcher, wybrać Epic, sprawdzić offline obraz/dźwięk, pierwszą walkę padem,
zapis/odczyt i wznowienie. Pobrać nowe logi /data/prospero-win/logs.
Nie ma jeszcze żadnej obserwacji Epic na PS4. Runtime jest zainstalowany.

Ponowna Verify-Reference po poprawce: 28 882 pliki, 30 planowanych adaptacji,
0 nieplanowanych zmian. Reports/reference-integrity.json.

Aktualizacja po poprawce intra: `Reports/build-WindowsLab-intro-fix.json` ma
Status=built, BuildReport Succeeded, 239 scen i 1 572 534 673 bajty. Launcher
poprawnie uznał wynik. 10/10 kontroli przechodzi w PowerShell 7 i 5.1; 6/6
PreparationGuard; 3/3 VideoCutsceneTests. W drugim teście na świeżym labowym
profilu gra przeszła z intra do Battleground_BirdCamp_01 i WorldMap_Generated,
bez wcześniejszego NullReference/odmowy załadowania sceny. Użytkownik potwierdził
dźwięk i zakończenie pierwszej walki. Pozostaje ostrzeżenie o animacji [Idle].
Raport: Reports/windows-intro-fix-observation.json; log ma tę samą nazwę playtestu.
Sterowanie użytkownika wykryto w oknie, więc nie przypisywać akcji agenta;
próba drag agenta została odrzucona. Podgląd zresetowano, obwódka usunięta.
Gra PC może nadal być otwarta i używana przez użytkownika — nie zamykać jej
bez potrzeby. Prefiks dla PS4 ma być świeży, bez kopiowania testowego profilu PC.

W kontenerze nadal trwa kompilacja host Wine; po jej sukcesie wykonać
Artifacts/prepare-epic-prefix.sh. Składnia sprawdzona; rzeczywiste wykonanie
i asercje wymagają gotowego Wine. Skrypt tworzy izolowany profil jako prospero,
dodaje DXVK x64 i pełny obecny player, potem uruchamia parser i walidator.
Nie uznawać samego przygotowanego skryptu za gotowy prefiks ani wdrożenie.

- **Dostęp**: zatwierdzone rozszerzone wykonanie działa dla WMI, FTP, Unity i
  Docker. Nie wracać do twierdzenia, że eskalacja jest wyłączona.
- **Unity**: pierwszy pełny WindowsLab build zaliczony w Unity 2021.3.6f1:
  239 scen, BuildReport Succeeded, 1 572 534 634 bajty. To player Windows,
  nie potwierdzenie działania gry przez Wine na PS4. Pierwotny launcher błędnie
  odrzucił świeży raport przez mieszane DateTime.Kind (UTC z JSON w PS7 vs
  lokalnie parsowany string). Build-Port normalizuje obie daty do UTC;
  regresja odtworzyła błąd, 10/10 kontroli launchera przechodzi. Zachowano
  pierwotny błędny raport; rewalidacja: Reports/windows-player-verified.json.
- **Runtime na PS4**: pakiet v0.0.9 przesłany do /data/pkg; ponowny odczyt
  potwierdził pełny SHA-256. Użytkownik potwierdził instalację i otwarty launcher
  na telewizorze. FTP potwierdza /user/app/GLDS10043 i /data/prospero-win/logs.
  Log Reports/ps4-runtime-session-0.log ma marker
  GLDS10043-02.99-profile-parser-fix i launcher video=ok pad=ok, apps=0.
  To test runtime'u, nadal bez przesłania i uruchomienia Epic.
- **Test PC**: pierwszy start pokazał obraz intra, następnie czarny ekran.
  Log Reports/WindowsLab-playtest.log: kliknięcie przed gotowością intra
  powoduje odmowę załadowania walki; kolejne Leave odczytuje null nazwy story
  i rzuca NullReferenceException. Prepare-Port adaptuje teraz
  VideoCutsceneStateMgr: gotowość przed pominięciem, jeden Leave, obsługa pustego
  identyfikatora. Trzy regresje wykonują prawdziwy kod scenki z kontrolowaną
  granicą Unity/usług: wcześniej 3 błędy, obecnie 3/3 zaliczone. To nie test wideo.
  Teraz 30 adaptacji. Trwa ponowny build: Reports/build-WindowsLab-intro-fix.json.
- **Zachowanie danych**: stary player przeniesiony do
  Artifacts/WindowsLab-before-intro-fix, jego receipt w Artifacts.
  Wyłącznie własny zapis PS4PortLab/EpicPortLab z nieudanego testu przeniesiono
  do Artifacts/WindowsLab-first-failed-save. Istniejący EpicPC nietknięty.
  Weryfikacja 28 882 plików pierwszego buildu: 29 planowanych zmian,
  0 nieplanowanych. Po poprawce intra należy wykonać nową weryfikację.
- **Wine**: Docker `epic-wine-lab`, /opt/prospero-win, dokładne commity poniżej.
  Host Wine wciąż się buduje. Zwiększono make z -j2 do -j4 przez łagodne
  przerwanie tylko zidentyfikowanego procesu make i wznowienie bez czyszczenia
  źródeł ani obiektów. Końcowe kroki: Artifacts/finish-host-wine.sh.
  Braki opcjonalnych bibliotek hosta (w tym OpenGL) są w configure.log;
  nie potwierdzono grafiki Wine. Dla Epic przygotowano DXVK 2.6.2 x64.
  Kandydat profilu przeszedł prawdziwy parser przypiętego upstreamu:
  Reports/orbis-win-pinned-profile.json. Prefiks nadal niegotowy.
- **Obserwacja i UI**: użytkownik sam potwierdzi test PS4 na telewizorze.
  Zgodził się także na krótkie sterowanie oknem Epic na PC. Po każdym teście
  podglądu resetować node_repl: użytkownik potwierdził, że usuwa to żółtą obwódkę.

Cel nadal otwarty: ponownie sprawdzić intro i pierwszą walkę PC, ukończyć zgodny
prefiks, przesłać pełną grę narzędziem upstream z ochroną symlinków i zapisów,
następnie test Epic na PS4 z obserwacją użytkownika. Bez zmiany referencji/silnika.

## Bieżąca sesja — 23 listopada 2026, dostęp zatwierdzony

Ten wpis zastępuje historyczne stwierdzenia poniżej o braku możliwości eskalacji.
W tej sesji `require_escalated` działa. WMI odczytało Windows 11 Home
10.0.26200, a FTP konsoli odpowiedziało `220 GoldHEN FTP server v2.2` i przyjęło
anonimowe logowanie. Listowanie katalogów orbis-win i GLDS10043 zwróciło 550;
nie wykonano transferu ani instalacji. Nie ustala to firmware ani zgodności gry.
Docker Desktop uruchomiono w tle, Linux Engine odpowiada. Kontener
`epic-wine-lab` przygotowuje zależności do zgodnego host Wine.

Pierwszy zatwierdzony build rozpoczął rzeczywisty import i kompilację, lecz
został przerwany podczas odświeżenia środowiska narzędzi. Potwierdzono brak
procesu Unity i wznowiono build, zachowując cache. Trwa import:
`Reports/UnityBuild-WindowsLab-203f73337c364f41a788642b22c9ab65.log`.
Nie uruchamiać kolejnej kopii przed sprawdzeniem procesu/blokady i wyniku.
Docelowy raport launchera: `Reports/build-WindowsLab-approved-retry.json`.
Brak jeszcze potwierdzenia buildu i testu gry. Stan bieżący:
`Reports/approved-session-progress.json`, `Reports/ftp-approved-inventory.json`.

Pobrano instrukcję i BUILD-MANIFEST dokładnego orbis-win v0.0.9 do prywatnego
Artifacts. Manifest wskazuje prospero-win
`2e7f5a52641047a7079cacdc0dd7a6d514e6a3fc`; jego WINE_COMMIT to
`490f6d5dcbb2a5047345b8af88d114bbcaad69a8`. Kod narzędzi jest w ignorowanym
Toolchains/prospero-win-release. Przygotowano kandydat profilu w Artifacts,
ale musi przejść rzeczywisty parser i nie ma jeszcze kompletnego prefiksu.
Referencja, licencje, istniejące zapisy i pliki konsoli bez zmian.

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

Czytaj także `AGENTS.md` i `docs/MIGRATION_STATUS.md`.
Stan na 22 listopada 2026: brak działającej gry na PS4 i brak gotowego playera Windows.
Użytkownik chce prywatnej instalacji na własnym PS4 i samodzielnego wykonywania
sprawdzeń/skryptów przez agenta; nie przekazywać mu kolejnych komend, jeśli agent
może wykonać je sam. Nie obiecywać wykonania ponad dostępne uprawnienia.

## Niezmienniki

- Jedyna referencja: `C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp`, tylko odczyt.
- Silnik: Unity 2021.3.6f1. Bez aktualizacji ani innych wersji gry.
- Adaptacje Game przez `Tools/Prepare-Port.ps1` i `PortOverlay/`.
- Nie publikować plików gry/SDK/kluczy/buildów. Brak licencji dystrybucyjnej gry.
- Zapisy laboratorium PS4PortLab/EpicPortLab oddzielone od profilu EpicPC użytkownika.
- Oddzielnie raportować implementację, kontrole statyczne, import/kompilację Unity,
  testy gry na PC, build PS4 oraz obserwację sprzętową. Nie zastępować gry hello-worldem.
- Oryginalne cztery lokalizacje miały wadliwe długości pól. Prepare-Port naprawia
  ramki z zachowaniem tekstów, po 5662 wpisy; nie podstawia Resources z 5603 wpisami.

## Narzędzia i wybrana droga

- Edytor istnieje: `C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe`.
  Wersja `2021.3.6f1_7da38d85baf6`; WindowsStandaloneSupport obecny.
  Nie zmieniano instalacji ani projektu PS3.
- Droga wybrana przez użytkownika: WindowsLab (Mono, x86_64), następnie eksperyment
  orbis-win na PS4. To nie natywny eksport Unity PS4 i nie potwierdzona zgodność Epic.
- Runtime orbis-win v0.0.9/02.99 pobrany w Toolchains/orbis-win-runtime; hash
  zgodny z Config/orbis-win.json. Instalatora PKG nie wykonano na konsoli.
- Potrzebny kompletny prefiks zgodnego Wine z działającego Linuksa i profil
  zweryfikowany z parserem autora. Nie tworzyć pustego prefiksu ani zgadywanego profilu.
- Natywna droga: brak Unity PS4Support i standardowego SDK. OpenOrbis jest lokalnie
  dostępne, podstawowe C++ skompilowano wcześniej, ale nie stanowi backendu Unity.
- Adres konsoli i zgłoszone środowisko: Config/target.json. Firmware/HEN niezweryfikowane.

## Najnowsze fakty i poprawki

1. Poprawiono Build-Port.ps1: hash rewizji w numerze wersji; zgodność z PowerShell5.1;
   zajęta blokada projektu odmawia startu, nieużywana pozostałość jest zachowywana
   i nie blokuje. 7/7 kontroli launchera. Nie zabijano procesów ani nie usuwano blokady.
2. Rzeczywisty log próby użytkownika:
   `Reports/UnityBuild-WindowsLab-38b3a58f45054ee3b372c995af0f8696.log`.
   Unity 2021 rozpoczęło import i kompilację pakietów; błędy Ads3.7.5
   (ScreenOrientation.Landscape) i ShaderGraph12.1.7 (Material.rawRenderQueue).
   Poprzednie twierdzenie „nigdy nie było importu” było niepełne. Import nie zakończył się sukcesem.
3. Prepare-Port usuwa tylko niewykorzystywane Ads i ShaderGraph; lock usuwa też
   nieosiągalne render-pipelines.core i searcher. Inne wersje zachowane, silnik bez zmian.
   3059 plików sprawdzonych pod kątem użycia; zero trafień API i zero plików shadergraph.
   Teraz 29 adaptacji (dodatkowo manifest i lock), 12 pochodnych prefabów fontów.
   6/6 PreparationGuard, w tym zależności i ochrona obcych edycji pakietów.
4. `Tools/Test-UnityAssemblyCompile.ps1` wykonał kompilator C# z Unity2021 na
   response files z prawdziwego importu. Firstpass, main, editor: 3/3 exit0.
   Z kopii rsp wyłączono 9 referencji bibliotek usuniętych pakietów na assembly,
   według asmdef; wyniki w oddzielnym Artifacts, nie w cache Unity.
   To kompilacja kodu z ustawieniami edytora, BEZ importu/serializacji zasobów lub buildu playera.
5. REA: skompilowane firstpass i main są IL-only, bez wymuszenia32bit. Main ma
   1560 deklaracji P/Invoke (1559 RCSSDK, 1 chimera), firstpass zero. Wcześniejsze
   zero dotyczyło 12 dostarczonych DLL pluginów. Nie potwierdzono wywołania tych
   importów podczas gry offline; bez atrap natywnych bibliotek.
6. Płaski SourceCompileAudit z API2021: referencja2 błędy, Game0, nowych0;
   dodano brakujący UNITY_5_5_OR_NEWER i zapis symboli. Nadal nie jest buildem Unity.

## Aktualne blokady wykonania

- Autonomiczny start Unity dochodzi do timeoutu IPC licencji i błędów WMI;
  zapasowy mechanizm odrzuca identyfikację maszyny. Exit0 nie oznacza sukcesu.
  `Reports/build-WindowsLab-autonomous.json`; brak playera i potwierdzenia BuildReport.
  Nie kasować licencji ani nie traktować problemu sesji jako dowodu jej nieważności na hoście.
- Ponowne WSL: E_ACCESSDENIED. Docker Desktop Linux Engine niedostępny.
- Ponowne FTP: host odrzuca dostęp do gniazda. Nie dowodzi awarii konsoli.
- Referencja nie zawiera gotowego Windows EXE. Brak prefiksu, wdrożenia i testu sprzętowego.
- Host ma też niedostępne CIM/tasklist/RestartManager. REA/Frida nie ma frida_binding.node;
  statyczne REA działa. Nie powtarzać identycznych prób bez zmiany warunków.
- Po usunięciu pakietów nie wykonano kolejnego importu Unity ani testu gry.

## Następny rzeczywisty etap

Pełny WindowsLab build w środowisku z działającą usługą licencji i WMI; potem
rozgrywka PC z osobnym zapisem. Następnie kompletny prefiks zgodnego Wine,
profil, prywatne wdrożenie przez dostępne FTP i test obrazu, dźwięku, pada,
zapisu i wznowienia na docelowym PS4. Bez dostępu do tych środowisk nie deklarować wydania.
Nie zmieniać silnika i nie zastępować gry innym projektem, żeby ominąć blokadę.

## Raporty

- unity-package-compatibility.json, preparation-guard-tests.json, patch-manifest.json
- unity-assembly-compile.json, unity-compiled-native-boundaries.json
- source-compile-audit-unity2021.json, build-launcher-checks.json
- build-WindowsLab-autonomous.json, build-PS4Standard-latest.json
- console-probe.json, reference-integrity.json: 28 882 pliki, 29 planowanych adaptacji, zero nieplanowanych zmian; Verified=true
- Starsze testy rozgrywki/usług i dokładne ograniczenia: docs/MIGRATION_STATUS.md.

Użytkownik prosi o ponytail, graphify i REA. Ponytail aktywne: minimum potrzebnych
zmian. Graphify query/memory wykonane; graf historyczny oznaczony .needs_update,
nie dowodzi bieżącego stanu. Instrukcje skillów odczytano wcześniej w sesji.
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

