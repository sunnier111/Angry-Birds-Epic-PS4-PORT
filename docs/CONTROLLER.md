# Sterowanie konsolowe Epic

Profil Orbis-Win uruchamia grę z `-epic-console`. Gra wybiera obiekty i pokazuje
podświetlenie zamiast wymagać przesuwania kursora.

| Przycisk | Działanie |
|---|---|
| Lewa gałka / krzyżak | Wybór ptaka, celu, poziomu lub przycisku menu |
| X | Zatwierdzenie; w walce najpierw ptak, potem cel i ponownie X |
| Kółko / Options | Zamknięcie informacji, anulowanie wybranego celu lub powrót |
| Trójkąt | Chili na wybranym ptaku, kiedy gra pozwala użyć umiejętności |
| L2 | Otwarcie lub zamknięcie oryginalnych szczegółów podświetlonej postaci |
| X w komiksie | Następna część; po ostatniej części przejście dalej |
| R1 w komiksie / filmie | Pominięcie |
| R1 podczas sceny fabularnej | Przełączenie istniejącego przyspieszenia sceny |

Wybrany poziom używa alternatywnego atlasu Hotspots_01 dostarczonego przez użytkownika.
Postać ma jasny obrys sylwetki, przygotowany do akcji ptak — turkusowy;
przyciski i obiekty gniazda mają obrys niebieski. Wybór tego samego ptaka jako celu używa jego umiejętności wsparcia.
Kółko najpierw zamyka szczegóły postaci; dopiero kolejne naciśnięcie anuluje cel.
Wybranie poziomu gałką przesuwa kamerę, ale samo nie uruchamia poziomu.
W gnieździe gałka/krzyżak wybiera także ptaki i dostępne obiekty obozu;
X otwiera ich oryginalny ekran. Ukryte, nieaktywne i zasłonięte obiekty są pomijane.

Okna potwierdzeń przejmują sterowanie od filmu, komiksu i mapy. Początkowo
podświetlona jest odpowiedź anulująca. Przycisk X wykonuje pojedynczą akcję;
przytrzymanie nie powinno wielokrotnie aktywować menu. Utrata fokusu lub ładowanie
czyści oczekującą akcję i zamyka szczegóły postaci.

Nie zmieniono statystyk, reguł walki, odblokowania poziomów ani ograniczeń
samouczka. Szczegóły i umiejętności pochodzą z istniejącej gry.

## Zakres sprawdzenia

Testy `ConsoleControlsTests` sprawdzają rzeczywisty algorytm wyboru.
`ConsoleControlFlowTests` uruchamiają rzeczywistą klasę obsługi sterowania
z kontrolowanymi granicami Unity i usług gry. Nie zastępują pada ani obrazu PS4.
Pełny build używa przypiętego Unity 2021.3.6f1.

Test playera PC 24 listopada potwierdził otwieranie szczegółów ptaka i przeciwnika,
blokowanie X przy otwartych szczegółach, zamknięcie kółkiem oraz późniejszy atak
sekwencją ptak–cel–X. Test używał klawiaturowych odpowiedników profilu Orbis-Win,
nie fizycznego pada PS4. Okna potwierdzeń sprawdzono w testach klasy sterowania;
próba powrotu podczas początkowego samouczka nie otworzyła okna w playerze.
Osobne potwierdzenie sprzętowe PS4 pozostaje niewykonane. Aktualny wynik jest
w `docs/HANDOFF.md` i `Reports/`.

Wersja selection-blue: obrys postaci po poprawce projekcji został potwierdzony przez
użytkownika w playerze PC. Agent zaobserwował zgodne niebieskie obrysy okrągłych
przycisków mapy i obiektu sklepu w gnieździe oraz wejście do gniazda przyciskiem X.
Nowa nawigacja gniazda ma cztery przypadki regresji w ConsoleControlFlowTests.
Nie oznacza to sprawdzenia tej wersji na sprzęcie PS4.

Obrysy postaci są widoczne podczas wyboru akcji. W czasie animacji ataków,
tury świń i automatycznej walki są ukryte. Turkusowy obrys pojawia się od razu
po wybraniu ptaka do akcji, także przed przesunięciem wyboru na cel.
Podpowiedzi używają oryginalnej czcionki AngryBirds-Regular, bez panelu tła.
Nowy ekran PlayStation Edition z natywnym paskiem występuje tylko przy starcie
gry; pozostałe ekrany ładowania zachowują oryginalny wygląd.
