# Weryfikacja materiałów — collab 05

Data: 30 listopada 2026. Środowisko wykonania: Linux, .NET SDK **10.0.404**, projekty **net10.0**.
W przykładzie testów użyto MSTest **4.0.2**, zgodnie z utworzoną konfiguracją szablonu.

| Kontrola | Wynik |
|---|---|
| C05A_Lista — kompilacja i uruchomienie | Bez błędów i ostrzeżeń; wynik zgodny z blokiem w tech i `wynik.txt`. |
| C05B_Katalog — kompilacja i uruchomienie | Bez błędów i ostrzeżeń; pusty katalog, znalezienie, brak, null i duplikat dały opisane wyniki. |
| Sekwencje zbierania, zużycia, odczytu i resetu w T5 | Przeliczone na niezależnym modelu kontrolnym; zgodne z podanymi wartościami. |
| Zmiana podglądu względem C4 | Jawnie dopisana w T5.13–T5.14: nowa notatka w pokoju 3. |

## Sprawdzenie całego pakietu 4–6

- Pięć osobnych programów konsolowych skompilowano z ostrzeżeniami traktowanymi jako błędy i uruchomiono. Każdy wynik porównano z zapisanym oczekiwaniem.
- Dwa listingi tworzące przykład biblioteki i MSTest zbudowano oraz wykonano jako rzeczywiste testy.
- Siedem bloków C# w materiałach porównano z plikami źródłowymi użytymi do kontroli.
- Sprawdzono polecenia migracji projektu, odwołania między projektami i konfiguracji testów na oddzielnym małym projekcie.
- Na niezależnym modelu obliczeniowym sprawdzono 45 warunków dotyczących sekwencji ruchów, energii, przedmiotów, zakończenia i podsumowania.
- Przejrzano wymagania, podział pracy dla par i trójek, przejścia między etapami oraz niezależność dodatków.
- Sprawdzono odsyłacze lokalne, identyfikatory wymagań i przypadków oraz zgodność czasów bloków z planem 10 + 5 + 5 lekcji.

## Granice tej weryfikacji

Sprawdzono przykłady i instrukcje. Nie otrzymano rozwiązań poszczególnych zespołów, więc nie deklaruje się przejścia ich testów gry.
Model kontrolny służył do sprawdzenia obliczeń w tabelach; nie jest rozwiązaniem uczniowskim ani testem ich implementacji.
Tabele T4–T6 są zadaniami odbiorowymi do wykonania na kodzie zespołów.
Nie uruchamiano MAUI ani emulatora. To zakres następnego collaba i szkolnego pilotażu.
