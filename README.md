# Angry Birds Epic — PS4 PORT

Stan: fundament portu i audyt źródła. Nie powstał jeszcze grywalny build PS4 ani PKG.
Cel użytkownika to PS4 z HEN/GoldHEN; szczegóły w `Config/target.json`.

Wybrany eksperyment: WindowsLab przez orbis-win. Konfiguracja i walidator są
przygotowane; runtime ani gra nie zostały uruchomione. Polecenia i aktualne
braki: [docs/ORBIS_WIN_RUN.md](docs/ORBIS_WIN_RUN.md).

Kopia robocza projektu znajduje się w `Game/`. Dekompilacja wejściowa pozostaje w
`C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp`. Wersja edytora: **Unity 2021.3.6f1**.
Nie otwieraj kopii w Unity 6000 bez świadomej decyzji o osobnej migracji silnika.

Dodano współdzielony kursor wejścia dla NGUI, mapy i gestów walki, anulowanie
ataków/przeciągania po utracie fokusu oraz poprawki trzech błędów kompilacji bazy.
Sterowanie to prototyp do sprawdzenia na PC. Mapowanie DualShocka na PS4 nie jest
jeszcze ustalone. Docelowa nawigacja po interfejsie i wybór celów wymagają dalszej pracy.

## Odtworzenie kopii i kontrole

W PowerShell uruchomionym w tym katalogu:

```powershell
.\Tools\Prepare-Port.ps1
dotnet run --project Tests/PointerTests
dotnet run --project Tests/InputBridgeTests -- Reports/input-bridge-checks.json
dotnet run --project Tests/StorageTests -- Reports/storage-checks.json
dotnet run --project Tests/ProfileLifecycleTests -- Reports/profile-lifecycle-checks.json
dotnet run --project Tests/LocalAssetsTests -- Reports/local-assets-checks.json
dotnet run --project Tests/LocalizationFlowTests -- Game Reports/localization-flow-checks.json
dotnet build Tests/UnityApiCompile
dotnet run --project Tools/EpicDataAudit -- Game Reports/data-audit.json
.\Tools\Invoke-Preflight.ps1
.\Tools\Test-Console.ps1
.\Tools\Verify-Reference.ps1
```

`Prepare-Port` odmawia nadpisania cudzych zmian w adaptowanych plikach.
`Prepare-Port` naprawia również długości pól ProtoBuf w czterech lokalizacjach
live, zachowując wszystkie 5662 wpisy każdego języka i oryginalne bajty tekstów.
Nie podmienia plików na starsze Resources. `EpicDataAudit` dla przygotowanego
`Game` odczytuje teraz 59 tabel oraz 22 lokalizacje bez błędów. Oryginalna
dekompilacja pozostaje niezmieniona i zawiera cztery wadliwe pliki wejściowe.
`Preflight` nadal zgłasza blokadę backendu Unity PS4.

Test naprawy danych:

```powershell
& 'C:\Users\brun1\AppData\Local\Python\pythoncore-3.14-64\python.exe' Tests/LocalizationFraming/test_repair.py -v
```

Pięć testów sprawdza m.in. długości UTF-8/varint, powtarzalność, błędne/niejednoznaczne
dane, ochronę cudzych zmian i wszystkie 11 rzeczywistych plików live. Python do
`Prepare-Port` można wskazać parametrem `-Python`; domyślny interpreter omija
alias WindowsApps i przekierowane `LOCALAPPDATA` w tym środowisku.

`UnityApiCompile` domyślnie używa obecnie zainstalowanych API Unity 6000.6.9f1;
to sprawdzenie nowych plików C#, bez importu zasobów i bez budowania gry.
Można wskazać inne API przez `-p:UnityManagedDir=".../Editor/Data/Managed"`.

## Prototyp sterowania na PC

F8 włącza/wyłącza podgląd sterowania kursorem. I/J/K/L przesuwa kursor,
Enter przytrzymuje/zwalnia gest, Escape anuluje gest lub wraca przez istniejący
rejestr akcji gry. U/O przybliża/oddala. Mysz zachowuje obsługę podstawowych gestów.
Domyślne przyciski i osie pierwszego pada są próbne dla PC, bez weryfikacji urządzeniem.
Prototyp używa czasu niezależnego od `timeScale` i jednej próbki wejścia na klatkę.
Podczas aktywnego sterowania połączenie jest sprawdzane co klatkę. Odłączenie
anuluje gest, a ponowne podłączenie z przytrzymanym przyciskiem nie klika.
12 testów mostka sprawdza faktyczny `PortInput` z kontrolowanym wejściem Unity;
to nadal nie jest obserwacja fizycznego pada.

## Zapis i zasoby offline

`Prepare-Port` ustawia tożsamość `PS4PortLab/EpicPortLab` także dla edytora.
Zapis PC tworzy plik tymczasowy, opróżnia bufor i wymienia poprzedni plik bez
usuwania go jako obejścia błędu. Liczby zapisuje niezależnie od języka systemu;
odczytuje też starsze liczby z przecinkiem. Reset usuwa pliki preferencji,
zachowując katalogi i sąsiednie dane. Osiem testów używa faktycznego
`StorageUnityImpl` oraz plików tymczasowych. **Nie jest to implementacja zapisu PS4.**

Naprawiono zakończenia operacji lokalnego providera oraz obsługę ścieżek
bezwzględnych/file URI przy sprawdzaniu plików, MD5 i usuwaniu. Dziesięć testów
łączy faktyczny provider, cache, loader i modele gry z kontrolowaną granicą Unity.
Sceny, wznowienie aplikacji i ekran wyników walki nadal wymagają uruchomienia w grze.

Zapis profilu serializuje teraz aktualny czas zapisu, aktywność i wersję klienta.
Przy odrzuconym zapisie lub wyjątku przywraca te trzy pola. Pusta serializacja
nie może wymazać profilu. Pauza zapisuje lokalny profil przed synchronizacją;
błąd jest logowany, a wznowienie ponawia nieudany zapis. Wznowienie używa jednego
snapshotu i zwalnia blokadę crona po błędzie planowania synchronizacji.
17 testów wykonuje faktyczny kod profilu, serializery, modele DLL i zapis plikowy
z kontrolowanymi zegarem, usługami zdalnymi i granicą Unity. Referencyjny kod
profilu/wznowienia daje w tym samym zestawie 15 niepowodzeń.

Przygotowanie rozpoznaje dokładny hash własnej poprzedniej adaptacji, aby można
było ją zaktualizować. Nadal odrzuca nieznane edycje i zmienioną referencję.
Cztery testy `Tests/PreparationGuard/Test-Guard.ps1` potwierdzają te granice.

Audyt `Tools/Audit-ResourceProviders.py` rozwiązuje klucze 2150 z 2151 deklaracji
w 79 providerach. `UpgradeChest_Large` ze sceny Root nie istnieje w referencji;
nie zastąpiono go innym prefabem. Aktywność tej deklaracji w grze nie jest ustalona.
Dwa testy audytu sprawdzają reguły lookup; wynik nie dowodzi importu ani zależności Unity.

## Wybór języka i fonty

Usunięto wymuszanie angielskiego dla naprawionych języków azjatyckich. Wybór
systemowy obsługuje osobne wartości ChineseSimplified/ChineseTraditional;
starszy kod Chinese korzysta poza Androidem z kultury interfejsu bez JNI.
22 sprawdzenia łączą faktyczny serwis języka, loadery, kompresję i serializer.
Wszystkie 11 języków live ładuje po 5662 wpisy zgodne z własnymi plikami.

`Prepare-Port` generuje też 12 brakujących prefabów fontów pod kluczami
`Resources/IBundles` używanymi przez dostarczony provider. Warianty powstają
z referencyjnych prefabów lite i wskazują dostarczone pełne TTF; nie wymagają
pobierania innych zasobów gry. Przełączanie fontów zachowuje referencje języków.

```powershell
& 'C:\Users\brun1\AppData\Local\Python\pythoncore-3.14-64\python.exe' Tests/FontResources/test_prepare.py -v
```

Cztery testy fontów sprawdzają powtarzalność, ochronę edycji i zgodność z faktycznymi
kluczami providera w scenie. Nie sprawdzają importu Unity ani renderowania glifów.
Wygenerowane prefaby i TTF pozostają wyłącznie w lokalnej kopii gry.

## Budowanie i aktualna blokada PS4

`Tools/Build-Port.ps1` uruchamia build wsadowy w przypiętym edytorze. Opcja
`-InspectOnly` sprawdza warunki bez uruchamiania Unity; `-Target WindowsLab`
wybiera lab PC, a `-Target PS4Standard` standardowy backend PS4. Nie nadpisuje
wcześniejszych wyników i wymaga świeżego potwierdzenia sukcesu z Unity.
Dokładne polecenia i przebieg pierwszej próby: [docs/CONSOLE_RUN.md](docs/CONSOLE_RUN.md).

Po zainstalowaniu zgodnego edytora projekt zawiera menu `Epic Port/Build Windows lab`.
Build laboratoryjny korzysta z osobnego katalogu zapisu (`PS4PortLab/EpicPortLab`).
Nie uruchamiano jeszcze importu w Unity ani gry na PC.

Menu `Build PS4 development player` jest przygotowane dla osobnej, standardowej
ścieżki Unity z modułem PS4 i zgodnym SDK. **Nie jest to exporter dla GoldHEN.**
Wymaga też jawnie zweryfikowanego profilu `Resources/EpicPort/ps4-input.json`.
Nie dodano fikcyjnego profilu z przyciskami uznanymi za działające na konsoli.

Dla homebrew trzeba najpierw zapewnić rzeczywisty backend/runtime Unity na PS4
albo zaplanować przeniesienie gry do innego runtime'u/silnika. OpenOrbis sam nie
dostarcza takiego eksportera Unity. Dostarczone później archiwum OpenOrbis zostało
rozpakowane do `Toolchains/OpenOrbis-llvm18/OpenOrbis/PS4Toolchain` i podłączone
przez `Config/toolchain.json`. clang/LLD 22 z zainstalowanego Unity kompilują
i linkują próbkę ABI do ELF64 x86-64. Nie uruchamiano jej na konsoli ani nie
pakowano jako gry. Gniazda sieciowe sesji nadal blokują połączenie z konsolą.

Sprawdzenie skonfigurowanego zestawu:

```powershell
.\Tools\Get-OpenOrbisTools.ps1
.\Tools\Test-OpenOrbis.ps1
```

Paczka użytkownika nie zawiera kompilatora ani backendu Unity. Nagłówki libc++
w tej paczce zgłaszają `_LIBCPP_VERSION=11000`; nazwa archiwum `llvm-18` nie
oznacza, że znajduje się w nim kompilator LLVM 18. Sprawdzone narzędzia i flagi
są zapisane w raporcie `Reports/native-toolchain-check.json`.

Dokładne wyniki, macierz systemów i następne zadanie: [docs/MIGRATION_STATUS.md](docs/MIGRATION_STATUS.md).
