# ParallelHasher

Aplikacja desktopowa WPF do obliczania skrótów SHA-256 plików z porównaniem wydajności pomiędzy przetwarzaniem sekwencyjnym a równoległym.

## Opis

ParallelHasher to narzędzie benchmarkowe, które demonstruje różnice w wydajności między sekwencyjnym i równoległym obliczaniem skrótów kryptograficznych. Aplikacja oblicza sumy kontrolne SHA-256 dla wszystkich plików w wybranym katalogu i wyświetla:

- Czas wykonania dla metody sekwencyjnej
- Czas wykonania dla metody równoległej
- Współczynnik przyspieszenia (speedup)
- Szczegółowe wyniki z hashami dla każdego pliku

## Funkcjonalność

- ✅ Wybór katalogu z przeglądarką folderów
- ✅ Opcja rekurencyjnego przeszukiwania podkatalogów
- ✅ Konfigurowalna liczba wątków (Max Degree of Parallelism)
- ✅ Pasek postępu z możliwością anulowania
- ✅ Porównanie wydajności sekwencyjnej vs. równoległej
- ✅ Wyświetlanie wyników w tabeli (ścieżka, rozmiar, status, hash, błędy)
- ✅ **Eksport wyników do CSV**
- ✅ **Eksport wyników do JSON**
- ✅ Obsługa błędów (zablokowane pliki, brak dostępu, itp.)

## Wymagania systemowe

- **System operacyjny:** Windows 10/11
- **.NET:** .NET 10.0 (lub nowszy)
- **IDE (opcjonalnie):** Visual Studio 2022, JetBrains Rider lub VS Code

## Jak uruchomić aplikację

### Opcja 1: Kompilacja ze źródeł

1. **Sklonuj repozytorium:**
   ```bash
   git clone https://github.com/TwojeKonto/ParallelHasher.git
   cd ParallelHasher
   ```

2. **Otwórz projekt:**
   - W Visual Studio: otwórz plik `ParallelHasher.sln`
   - W JetBrains Rider: otwórz plik `ParallelHasher.sln`
   - W terminalu: przejdź do katalogu projektu

3. **Zbuduj i uruchom:**

   **Visual Studio / Rider:**
   - Naciśnij `F5` lub kliknij przycisk "Run"

   **Wiersz poleceń:**
   ```bash
   cd ParallelHasher
   dotnet build
   dotnet run
   ```

### Opcja 2: Uruchomienie z pliku wykonywalnego

Po zbudowaniu projektu, plik `.exe` znajdziesz w:
```
ParallelHasher/bin/Debug/net10.0-windows/ParallelHasher.exe
```
lub
```
ParallelHasher/bin/Release/net10.0-windows/ParallelHasher.exe
```

Wystarczy kliknąć dwukrotnie na plik `ParallelHasher.exe`.

## Jak używać

1. **Wybierz folder:**
   - Wpisz ścieżkę ręcznie lub kliknij przycisk **"Browse..."**

2. **Skonfiguruj opcje:**
   - **Include subfolders:** Zaznacz, aby przeszukiwać podkatalogi rekurencyjnie
   - **File pattern:** Wzorzec plików (domyślnie `*.*` dla wszystkich plików)
   - **Max threads (DOP):** Liczba równoległych wątków (puste = liczba rdzeni procesora)

3. **Uruchom benchmark:**
   - Kliknij przycisk **"Start (Sequential + Parallel)"**
   - Aplikacja najpierw wykona przetwarzanie sekwencyjne, następnie równoległe
   - W dowolnym momencie możesz kliknąć **"Cancel"** aby przerwać operację

4. **Zobacz wyniki:**
   - **Benchmark Summary:** Czasy wykonania i współczynnik przyspieszenia
   - **Tabela wyników:** Szczegóły dla każdego pliku (ścieżka, rozmiar, hash SHA-256, błędy)

5. **Eksportuj wyniki:**
   - Kliknij **"Export CSV"** aby zapisać wyniki do formatu CSV (kompatybilnego z Excel)
   - Kliknij **"Export JSON"** aby zapisać wyniki w formacie JSON
   - Plik zostanie zapisany z automatyczną nazwą zawierającą timestamp

## Technologie i mechanizmy równoległości

- **Framework:** WPF (.NET 10.0)
- **Mechanizmy równoległości:**
  - `Parallel.ForEach` z konfigurowalnymi `ParallelOptions`
  - `ConcurrentBag<T>` do thread-safe zbierania wyników
  - `Interlocked.Increment` do atomowego licznika postępu
  - `Progress<T>` do synchronizacji z wątkiem UI
  - `CancellationToken` do obsługi anulowania operacji

## Struktura projektu

```
ParallelHasher/
├── ParallelHasher/
│   ├── MainWindow.xaml          # UI aplikacji
│   ├── MainWindow.xaml.cs       # Logika okna głównego
│   ├── Models/
│   │   ├── HashResult.cs        # Model wyniku hashowania
│   │   ├── ProgressInfo.cs      # Model informacji o postępie
│   │   └── RunResult.cs         # Model wyniku benchmarku
│   ├── Services/
│   │   └── HashingService.cs    # Serwis hashowania (sekwencyjny i równoległy)
│   └── ParallelHasher.csproj
├── TestData/                     # Katalogi testowe z plikami
└── README.md
```

## Przykładowe wyniki

Dla katalogu z 1000 plikami (łącznie ~500 MB):
- **Sequential:** 2500 ms
- **Parallel (8 threads):** 350 ms
- **Speedup:** 7.14x

*Wyniki mogą się różnić w zależności od sprzętu, liczby plików i ich rozmiaru.*

## Testowanie

Projekt zawiera katalog `TestData/` z różnymi zestawami testowymi:
- `small/` - małe pliki
- `medium/` - średnie pliki
- `large/` - duże pliki
- `mixed/` - mieszanka różnych rozmiarów
- `empty/` - puste pliki


## Autor

Michal Wyczyńskie - 231705
