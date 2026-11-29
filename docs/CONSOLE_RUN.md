# Przygotowanie builda i próby na PS4

Obecny wynik: **BLOCKED**, Unity nie zostało uruchomione. Brakuje edytora
2021.3.6f1, standardowego zestawu Unity PS4 i zweryfikowanego profilu wejścia.
Niezależnie od tych braków ścieżka silnika na konsoli homebrew pozostaje
nierozwiązana. OpenOrbis przeszedł próbę natywnego linkowania, ale nie buduje gry Unity.

## Polecenia lokalne

```powershell
.\Tools\Prepare-Port.ps1
.\Tools\Build-Port.ps1 -Target WindowsLab -InspectOnly
.\Tools\Build-Port.ps1 -Target PS4Standard -InspectOnly
```

Po dostarczeniu zgodnego edytora można pominąć `-InspectOnly`, aby wykonać build.
Opcjonalny `-UnityEditorPath` wskazuje Unity.exe; skrypt sprawdza wersję pliku,
nie przyjmuje dowolnego edytora jako zgodnego. Nie podmieniaj Unity 2021 na Unity 6000.
PS4Standard oznacza standardowy backend Unity; nie jest to komenda eksportu homebrew.

Skrypt odmawia nadpisania niepustego katalogu wynikowego oraz uruchomienia
drugiego edytora na otwartym projekcie. Dotychczasowy build należy zachować lub
przenieść ręcznie. Nie kasuje wyników ani zapisów. Raport `Reports/build-*.json`
powstaje także po błędzie. Wywołanie Unity ma osobny log. Build zakończony sukcesem
zapisuje świeże potwierdzenie `Game/Builds/build-*.json` z wynikiem Unity,
wersją silnika, liczbą scen, ścieżką i rozmiarem wyniku. Sam exit 0 nie wystarcza.
Raporty i logi nie są dowodem poprawnej rozgrywki.

## Próba na konsoli po uzyskaniu działającego backendu

Najpierw ustalić zgodność wynikowego formatu i sposobu pakowania z rzeczywistym
środowiskiem użytkownika. Nie wywodzić kompatybilności ze zgłoszonej nazwy HEN
ani samego połączenia FTP. Na tym etapie nie ma pliku gry do instalacji.

Przed transferem zachować hash i raport konkretnego builda oraz potwierdzić
tożsamość konsoli i wersje jej środowiska. Wybrać profil testowy z osobnym zapisem;
nie nadpisywać istniejącego EpicPC ani innych zapisów. Pakowanie, instalacja
i uruchomienie wymagają osobnych dowodów. Żaden z obecnych skryptów nie wdraża gry.

Pierwsza sesja powinna odnotować kolejno: zimny start offline do mapy, pełną
początkową walkę padem, powrót do mapy, zapis i ponowne uruchomienie, odłączenie
pada podczas gestu, pauzę/wznowienie oraz odmowę zapisu i odzyskanie po niej.
Sprawdzić polski/angielski i przełączenie CJK z fontami. Zmierzyć czasy klatek
i pamięć na bazowym PS4; 1080p/60 pozostaje celem, nie wynikiem pomiaru.
Oddzielić obserwacje sprzętowe od wyników testów .NET i od logów kompilatora.

Znany brak danych: `UpgradeChest_Large` nie występuje w referencji; osiągalność
tej deklaracji wymaga testu gry. Nie zamieniać skrzyni na inny prefab bez analizy.
