# Ocena materiałów: Unity PS4 do FPKG

Stan weryfikacji: 19 listopada 2026. Nie wykonano nowego builda ani zmiany silnika.

## Co udało się potwierdzić

| Materiał | Dowód | Granica zastosowania |
|---|---|---|
| [PSXHax, strona 3](https://www.psxhax.com/threads/how-to-compile-and-build-with-unity-for-ps4-fpkg-by-retrogamer74.5188/page-3) | Bezpośredni odczyt nie powiódł się; przeglądarka zablokowała domenę polityką bezpieczeństwa | Nie oceniono komentarzy ze strony 3 i nie zakłada się, że są identyczne z pierwotną instrukcją |
| [Oryginalny poradnik RetroGamer74](https://github.com/RetroGamer74/HowToBuildWithUnityPS4FakePKG) | Autor opisuje Unity 2017.2.0p2, pasujący moduł Unity PS4 i osobny SDK PS4, a potem tworzenie pakietu | Potwierdza historyczną ścieżkę Unity do FPKG; nie dowodzi zgodności z Unity 2021.3.6f1 |
| [PSX-Place: Unity 2021.3+](https://www.psx-place.com/threads/setting-up-unity-2021-3-lts-or-higher-for-ps4-homebrew-dev-need-guidance.51099/) | Dostępna strona zawiera pytanie autora z 18 września 2026 o środowisko dla nowszego Unity | W odczytanej treści nie ma odpowiedzi z działającą konfiguracją ani numerami zgodnego SDK/modułu |
| [Oficjalny opis Unity dla PlayStation](https://unity.com/solutions/playstation) | Unity opisuje dostęp do platformowego dodatku/build modules oraz budowanie formatu pakietu | Nie publikuje tu konkretnej pary modułu i SDK dla tego projektu |

## Wniosek dla PS4 PORT

Preferowana ścieżka pozostaje oparta na Unity: **2021.3.6f1 z pasującym modułem
PS4 i wspieranym przez ten moduł SDK → rzeczywisty build gry → osobno sprawdzony
etap pakowania na konsolę użytkownika**. To plan do zweryfikowania, nie działający
pipeline. Nie znaleziono w tych materiałach potwierdzonej konfiguracji 2021.3.6f1.

Nie ma podstaw do cofania projektu do 2017 ani kopiowania ustawień publikacji
starego poradnika do wersji 2021 bez testu. Odtwarzanie gry na innym silniku jest
osobnym wariantem; te linki nie uzasadniają rozpoczęcia takiej przebudowy.

OpenOrbis, które już przechodzi test natywnej kompilacji/linkowania, nie dostarcza
modułu Unity. Samo pakowanie istniejącego programu też nie wykonuje kompilacji
scen, skryptów ani runtime'u silnika.

## Kolejność dalszych prac

1. Zidentyfikować zgodny zestaw edytor/moduł PS4/SDK i jego wymagania w dokumentacji
   dostarczonej z modułem. Aktualnie brak lokalnego modułu oraz tego SDK.
2. Zaimportować i skompilować kopię projektu w przypiętej wersji Unity; zachować log.
3. Wykonać build PS4 i dopiero na jego rzeczywistych plikach sprawdzić pakowanie.
4. Zweryfikować start, wejście i zapis na konsoli; test linkera nie zastępuje tego kroku.

Nie pobierano komponentów ani załączników z poradnika. Nie zmieniano SDK,
Publishing Tools, wersji Unity, danych gry ani ustawień konsoli.
