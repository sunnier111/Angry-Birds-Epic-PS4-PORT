# Epic przez orbis-win — wybrana próba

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


## PowerShell 5.1: blokada uruchamiania skryptów

Zrzut użytkownika pokazał PSSecurityException przed startem Unity.
Build-Port.ps1 dostosowano do .NET Framework/PowerShell 5.1: używa
ProcessStartInfo.Arguments z cytowanymi ścieżkami zamiast niedostępnego ArgumentList.
Inspekcja WindowsLab przez Windows PowerShell 5.1 przeszła; Unity nie uruchamiano
w tej inspekcji. Raport: Reports/build-WindowsLab-ps51-inspection.json.

W zwykłym terminalu użytkownika, w katalogu PS4 PORT, wykonać:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath 'C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe'
```

ExecutionPolicy dotyczy tylko nowego procesu; nie zmienia ustawień na stałe.
To usuwa lokalną blokadę skryptu. Nie potwierdza usunięcia wcześniejszego
problemu z licencją, importu Unity, gotowego Windows Player ani działania na PS4.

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

## Aktualizacja po pobraniu, 22 listopada 2026, 16:49 UTC

Oba pliki z `Reports/prerequisite-downloads.json` są lokalnie dostępne.
Ponowne SHA-256 potwierdziło przypięty pakiet orbis-win oraz instalator Unity
2021.3.6f1 (A17EFFB06C2CE56D3699F5713E47E9F7BDFFC797ABE6E13595A2D867093083FD).
Podpis instalatora ma status Valid i wskazuje Unity Technologies ApS.
Historyczne informacje o braku pobranych plików poniżej są nieaktualne.

Próba uruchomienia instalatora przez Process.Start, z `/S` i docelowym katalogiem
`Toolchains/Unity/2021.3.6f1`, została odrzucona przed uzyskaniem procesu:
„Nieprawidłowa relokacja biblioteki DLL systemu”. Nie ustalono przyczyny.
Nie wykonywano eskalacji uprawnień ani zmian systemowych w celu obejścia błędu.
Dokładny wynik: `Reports/unity-2021-install.json`. Nie ma zainstalowanego edytora
2021.3.6f1 ani wykonanego importu, kompilacji Unity czy testu gry.

Ponowne `Prepare-Port.ps1` zakończyło się sukcesem: 27 adaptacji i 12 prefabów
fontów; referencja pozostaje bez zmian. Inspekcja WindowsLab nadal zgłasza
brak przypiętego edytora. Pakiet runtime nie jest już brakującym wejściem,
ale nadal potrzebne są Windows Player oraz kompletny prefiks Wine z profilem.
Nie wykonano builda PS4, transferu ani obserwacji sprzętowej.

Następny krok wymaga uruchomienia instalatora w zwykłej sesji Windows:

```powershell
& 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT\Toolchains\orbis-win-runtime\UnitySetup64-2021.3.6f1.exe'
```

Wybrać katalog instalacji `C:\Users\brun1\Documents\ChatGPT\PS4 PORT\Toolchains\Unity\2021.3.6f1`.
Po ukończeniu instalacji i zapewnieniu aktywnej licencji:

```powershell
Set-Location -LiteralPath 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT'
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath "$PWD\Toolchains\Unity\2021.3.6f1\Editor\Unity.exe"
```

Jeśli instalacja użyje innego katalogu, podać rzeczywistą ścieżkę przez
`-UnityEditorPath`. Nie otwierać projektu w Unity 6000 jako zamienniku.

Użytkownik wybrał tę ścieżkę 22 listopada 2026. Jest to eksperymentalne
uruchomienie Windows Player przez Wine na PS4. Nie jest natywnym buildem gry PS4.
Nie zmieniono silnika, danych ani implementacji rozgrywki na inną wersję.

Konfiguracja: `Config/orbis-win.json`. Przypięto wydanie autora v0.0.9,
APP_VER 02.99 i opublikowany SHA-256 instalatora. Nie pobrano instalatora.
Nie używać automatycznie dowolnego pliku opisanego jako latest.

## Lokalna sekwencja

```powershell
.\Tools\Prepare-Port.ps1
.\Tools\Build-Port.ps1 -Target WindowsLab
& 'C:\Users\brun1\AppData\Local\Python\pythoncore-3.14-64\python.exe' Tools/Prepare-OrbisWin.py
```

Pierwszy build wymaga Unity 2021.3.6f1 Windows, bez modułu PS4. Standardowy
WindowsLab używa Mono i oddzielnej tożsamości zapisu. Nie czytać istniejącego
profilu EpicPC. Build, import i pierwsza walka na PC nie zostały wykonane.

`Prepare-OrbisWin.py` domyślnie sprawdza:

- Game/Builds/WindowsLab: EXE x86_64 i podstawowe pliki Mono playera;
- Toolchains/orbis-win-runtime: instalator o hashu przypiętego wydania;
- Artifacts/orbis-win-library: prefiks epic-port-lab i odpowiadający mu profil.

Ścieżki można wskazać przez `--game`, `--runtime`, `--library` i `--report`.
Narzędzie tylko czyta wejścia i zapisuje raport. Nie tworzy profilu o zgadywanej
składni, nie kopiuje zapisów i niczego nie wysyła na konsolę. Pliki gry,
prefiks i instalator pozostają wyłączone z pakietu narzędzi.

Na działającym Linuksie przygotować kompletny prefiks Wine narzędziami upstream
w rewizji zgodnej z wybranym runtime'em. Umieścić player w
`drive_c/Games/EpicPortLab`, a profil w `profiles/epic-port-lab.profile`.
Profil musi nazywać właściwy EXE, prefiks, architekturę i renderer. Dokumentacja
przykładu pe32 nie wystarcza do potwierdzenia parsera dla naszego x86_64.
Następnie sprawdzić pełne zależności, DXVK i Mono oraz zachowanie na sprzęcie.
Wynik `inputs-present-unverified` potwierdza wyłącznie lokalne warunki,
nie poprawność całego prefiksu ani działanie gry.

## Wyniki bieżącej próby

`Reports/orbis-win-preparation.json`: blocked — brak playera, runtime'u
i prefiksu. `Reports/build-WindowsLab.json`: blocked — brak edytora.
Git clone orbis-win zatrzymał się na `Could not resolve host: github.com`.
Z wcześniejszych prób: WSL zwraca E_ACCESSDENIED, Docker Linux Engine niedostępny.
Nie pobrano ani nie wykonano zewnętrznego kodu. Nie ma instalacji konsolowej.

Sześć testów walidatora przechodzi na syntetycznych plikach. Obejmują zły hash,
nieprawidłowy EXE, starą kopię w prefiksie, obcy profil, brak rejestru i brak
fałszywego potwierdzenia wykonania. Nie są testami samego Wine.

## Źródła i dalszy pomiar

- [Wydanie runtime'u](https://github.com/plastikman/orbis-win/releases/tag/v0.0.9)
- [Instalacja gier](https://github.com/plastikman/orbis-win/blob/main/docs/INSTALLING-GAMES.md)
- [Architektura upstream](https://github.com/mpereiraesaa/prospero-win/blob/main/docs/ARCHITECTURE.md)

Autor wydania v0.0.8 opisuje renderowanie niektórych 64-bitowych tytułów, ale
również zatrzymania podczas startu. To nie potwierdza Epic. Po dostarczeniu
wszystkich wejść potrzebna jest osobna próba zgodności konsoli, uruchomienia
Mono/UnityPlayer, obrazu, dźwięku, wejścia, zapisu oraz wznowienia. Zachować logi
konkretnej sesji. Pakiet orbis-win jest hostem runtime'u, nie gotowym pakietem Epic.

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