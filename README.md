# Minesweeper (Saper)

Projekt saper w architekturze klient-serwer napisany w C# (.NET 8). Serwer generuje planszę i zapisuje gry w bazie danych, klient WPF wyświetla grę i komunikuje się z serwerem przez gRPC.

## Struktura projektu

```
Saper.sln
├── WpfApp1/   – klient WPF (Klient.csproj)
├── Client/    – alternatywny klient WPF (Client.csproj)
├── Server/    – serwer ASP.NET Core gRPC (Server.csproj)
├── Common/    – wspólne modele i definicja proto (Common.csproj)
└── Tests/     – testy jednostkowe (Tests.csproj)
```

## Technologie

- **.NET 8 / C#**
- **WPF** – interfejs graficzny klienta
- **gRPC** – komunikacja klient-serwer
- **RavenDB** – baza dokumentowa do przechowywania gier
- **xUnit** – testy jednostkowe

## Wymagania

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [RavenDB](https://ravendb.net/download) uruchomiony lokalnie na `http://localhost:8080` z bazą danych o nazwie `Game`

## Uruchomienie

### 1. Serwer

```bash
cd Server
dotnet run
```

Serwer startuje na `http://localhost:5198` (HTTP) i `https://localhost:7294` (HTTPS).

### 2. Klient

```bash
cd WpfApp1   # lub cd Client
dotnet run
```

Klient łączy się z serwerem przez gRPC.

## Jak działa

1. Klient wysyła do serwera żądanie `StartGame` z parametrami: liczba wierszy, kolumn i bomb oraz nazwa gracza.
2. Serwer generuje planszę (losowo rozmieszcza bomby, oblicza liczby sąsiadujące), zapisuje grę w RavenDB i odsyła planszę do klienta.
3. Klient wyświetla otrzymaną planszę.

### Stany komórek (`CellState`)

| Wartość | Opis |
|---------|------|
| `Empty` (0) | Puste pole |
| `Number1`–`Number8` (1–8) | Liczba bomb w sąsiedztwie |
| `Bomb` (100) | Bomba |
| `Undefined` (200) | Nieujawnione pole |

## Autorzy

- Łukasz Blok
