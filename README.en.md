# Minesweeper

A client-server Minesweeper game written in C# (.NET 8). The server generates the board and stores games in a database; the WPF client displays the game and communicates with the server via gRPC.

## Project Structure

```
Saper.sln
├── WpfApp1/   – WPF client (Klient.csproj)
├── Client/    – alternative WPF client (Client.csproj)
├── Server/    – ASP.NET Core gRPC server (Server.csproj)
├── Common/    – shared models and proto definition (Common.csproj)
└── Tests/     – unit tests (Tests.csproj)
```

## Technologies

- **.NET 8 / C#**
- **WPF** – graphical user interface
- **gRPC** – client-server communication
- **RavenDB** – document database for storing games
- **xUnit** – unit testing

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [RavenDB](https://ravendb.net/download) running locally on `http://localhost:8080` with a database named `Game`

## Running the Application

### 1. Server

```bash
cd Server
dotnet run
```

The server starts on `http://localhost:5198` (HTTP) and `https://localhost:7294` (HTTPS).

### 2. Client

```bash
cd WpfApp1   # or cd Client
dotnet run
```

The client connects to the server via gRPC.

## How It Works

1. The client sends a `StartGame` request to the server with parameters: number of rows, columns, bombs, and the player's name.
2. The server generates a board (randomly places bombs, calculates neighboring numbers), saves the game to RavenDB, and returns the board to the client.
3. The client displays the received board.

### Cell States (`CellState`)

| Value | Description |
|-------|-------------|
| `Empty` (0) | Empty cell |
| `Number1`–`Number8` (1–8) | Number of neighboring bombs |
| `Bomb` (100) | Bomb |
| `Undefined` (200) | Unrevealed cell |

## Authors

- Łukasz Blok
