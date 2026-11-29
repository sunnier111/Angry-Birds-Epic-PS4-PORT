# Ścieżki silnika — sprawdzenie 22 listopada 2026

Nie powstał build PS4. Nie znaleziono potwierdzonego publicznego zamiennika
backendu Unity dla tego projektu 2021.3.6f1. Znaleziono dodatkową ścieżkę
eksperymentalną: uruchomienie Windows Player przez orbis-win na PS4.

| Kandydat | Ustalenie | Przydatność dla Epic |
|---|---|---|
| Oficjalny moduł Unity PlayStation | Unity kieruje dostęp przez program deweloperski PlayStation i Unity Pro | Właściwy rodzaj backendu; publiczna strona nie potwierdza dostępności historycznej pary 2021.3.6f1/SDK ani pracy na konsoli użytkownika |
| UnityOrbisBridge | Biblioteka PRX/DLL instalowana w Plugins istniejącego projektu Unity | Integracja funkcji systemowych; z dokumentacji nie wynika zastąpienie eksportera/runtime'u Unity |
| OpenOrbis | Nagłówki, biblioteki importowe i narzędzia natywne | Dostępne lokalnie; nie implementują scen, NGUI, SmoothMoves ani Unity Player |
| Homebrodot | Lista platform projektu obejmuje m.in. PSP, Vitę i Switch; nie wymienia PS4 | Nie jest potwierdzonym backendem dla tego zadania |
| ps4-kit | Natywny runtime, warstwa GPU i narzędzia dla portów C/C++ | Kandydat infrastruktury przy osobnej przebudowie; nie importer projektu Unity |
| orbis-win | Autor opisuje Wine na Orbis OS i wyniki innych gier z jednej konsoli PS4 Pro | Kandydat do osobnej próby Windows Player, bez konwersji scen; brak wyniku Epic |

## Najbliższy eksperyment bez Unity PS4

Zachować Game i Unity 2021.3.6f1. Zbudować WindowsLab; backend Unity Windows
nadal jest potrzebny do utworzenia programu z samej dekompilacji. Najpierw
rozegrać walkę i sprawdzić zapis na PC. To osobna obserwacja od uruchomienia PS4.

Następnie ocenić WindowsLab w orbis-win. Autor wymaga kompletnego prefiksu
przygotowanego na Linuksie przy użyciu Wine zgodnego z wydaniem runtime'u.
Profil musi odpowiadać rzeczywistej architekturze EXE. Nasz plan WindowsLab jest
64-bitowy; nie kopiować do niego przykładowego profilu pe32. Potwierdzić obsługę
architektury, UnityPlayer i dostarczonego Mono przed tworzeniem profilu do wdrożenia.
Dobór renderera i wejścia wymaga próby, nie ma zweryfikowanego presetu Epic.

Nie przesyłać samego EXE ani pustego prefiksu. Nie kopiować istniejących zapisów
użytkownika. Nie zmieniać firmware ani instalacji konsoli na podstawie wyników
autora z innego urządzenia. Ta ścieżka jest warstwą zgodności, nie natywnym portem.

## Stan wykonania w tej sesji

- Brak wygenerowanego WindowsLab i brak lokalnego edytora 2021.3.6f1.
- WSL: wywołanie listy dystrybucji zwróciło Wsl/E_ACCESSDENIED.
- Docker: brak dostępnego serwera Docker Desktop Linux Engine.
- Nie utworzono prefiksu Wine; nie pobrano ani nie uruchomiono runtime'u.
- Brak testu Epic w Wine, pakowania PS4, instalacji i obserwacji konsoli.

Nie zmieniono aktywnego backendu ani wersji silnika. Następna użyteczna próba
tej alternatywy wymaga Windows Player oraz działającego hosta Linux i dopiero
potem weryfikacji runtime'u na docelowej konsoli.

## Źródła pierwotne

- https://unity.com/solutions/playstation
- https://github.com/ItsJokerZz/UnityOrbisBridge
- https://github.com/OpenOrbis/OpenOrbis-PS4-Toolchain
- https://github.com/Homebrodot
- https://github.com/iHaiDeeZ/ps4-kit
- https://github.com/plastikman/orbis-win
- https://github.com/plastikman/orbis-win/blob/main/docs/INSTALLING-GAMES.md
- https://github.com/plastikman/orbis-win/blob/main/docs/HARDWARE-STATUS.md
