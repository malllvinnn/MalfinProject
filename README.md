<p align="center">
  <img src="https://img.shields.io/badge/author-Muhammad%20Malfin-blueviolet" />
  <img src="https://img.shields.io/badge/language-C%23-239120" />
  <img src="https://img.shields.io/badge/framework-.NET%208-512BD4" />
  <img src="https://img.shields.io/badge/testing-NUnit-2C8EBB" />
  <img src="https://img.shields.io/badge/logging-Serilog-4B5563" />
  <img src="https://img.shields.io/badge/console_ui-Spectre.Console-7C3AED" />
  <img src="https://img.shields.io/badge/diagram-Mermaid-FF3670" />
</p>

# Domino Game (C# Console)

This is an individual project made with C# (.NET 8).
I use OOP and interface-based design.
The game runs in terminal using Spectre.Console.
Game rules are in the service layer.
I also added unit tests for main game flows.

This project is part of my C# learning journey.

## Highlights

- Clear domino domain structure (`Entities`, `Interfaces`, `Enums`, `Services`, `UI`)
- Main game engine in `GameLogic` (turn flow, place domino, draw, blocked game, winner)
- Event-based flow for turn change and game end (`TurnChanged`, `GameEnded`)
- Unit tests with NUnit for positive, negative, and edge cases
- Serilog logging to track game behavior
- Mermaid class diagram for architecture documentation

## Tech Stack

| Layer         | Technology             |
| ------------- | ---------------------- |
| Language      | C#                     |
| Runtime       | .NET 8                 |
| Project Model | .NET Solution (`.sln`) |
| Testing       | NUnit                  |
| Logging       | Serilog + File Sink    |
| Console UI    | Spectre.Console        |
| Diagram       | Mermaid                |

## Project Structure

```text
.
├── CsharpJourney.sln
├── DominoGame/
│   ├── Program.cs
│   ├── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   ├── Services/
│   ├── UI/
│   ├── Docs/
│   │   ├── DominoGame.mmd
│   │   └── Images/
│   └── logs/
└── DominoGame.Tests/
    └── GameLogic.Tests.cs
```

## Domain Design (Mermaid)

This diagram shows the main class design of this project.

```mermaid
classDiagram
    direction TB

    %% Associations
    GameLogic --> GameStatus
    GameLogic --> WinCondition

    %% Dependencies
    GameLogic ..> TurnAction
    GameLogic ..> PlacementSide
    GameLogic ..> PlacementOrientation
    GameLogic ..> IDomino

    %% Compositions
    GameLogic *-- IBoard

    %% Agregations
    IBoard o-- IDomino
    IDrawPile o-- IDomino
    GameLogic o-- IDrawPile
    GameLogic o-- IPlayer

    %% Realizations
    Domino ..|> IDomino
    Player ..|> IPlayer
    Board ..|> IBoard
    DrawPile ..|> IDrawPile

    %% Enumerations
    class GameStatus {
        NotStarted
        InProgress
        Blocked
        Finished
    }

    class PlacementSide {
        Left
        Right
    }

    class PlacementOrientation {
        Horizontal
        Vertical
    }

    class WinCondition {
        EmptyHand
        FewestPips
    }

    class TurnAction {
        PlayDomino
        DrawDomino
        Skip
    }

    %% Interfaces
    class IDomino {
        +int LeftPips
        +int RightPips
        +bool IsDouble
    }

    class IPlayer {
        +string PlayerName
    }

    class IBoard {
        +List~IDomino~ BoardDominoes
        +int LeftOpenEnd
        +int RightOpenEnd
    }

    class IDrawPile {
        +List~IDomino~ Dominoes
    }

    %% Class Concrete
    class Domino {
        +int LeftPips
        +int RightPips
        +bool IsDouble
        +Domino(int leftPips, int rightPips)
    }

    class Player {
        +string PlayerName
        +Player(string playerName)
    }

    class Board {
        +List~IDomino~ BoardDominoes
        +int LeftOpenEnd
        +int RightOpenEnd
        +Board(List~IDomino~ boardDominoes)
    }

    class DrawPile {
        +List~IDomino~ Dominoes
        +DrawPile(List~IDomino~ dominoes)
    }

    class GameLogic {
        %% Fields / Properties
        -Dictionary~IPlayer, List~IDomino~~ _hands
        -List~IPlayer~ _players
        -IBoard _board
        -IPlayer _winner
        -IDrawPile _drawPile
        -int _currentPlayerIndex
        -int _consecutiveSkips
        -GameStatus _gameStatus
        -WinCondition _winCondition

        %% Events Delegates
        +EventHandler TurnChanged
        +EventHandler GameEnded

        %% Constructors
        +GameLogic(List~IPlayer~ players, IDrawPile drawPile)

        %% Lifecycle (public)
        +StartGame() : void
        +GetWinner() : IPlayer
        +GetWinConditions() : WinCondition

        %% Actions (public)
        +PlayTurn(IPlayer player, IDomino domino, PlacementSide side, PlacementOrientation orientation) : TurnAction
        +DrawCard(IPlayer player) : void
        +AdvanceTurn() : void

        %% Get Info Game and Turn
        +GetStatus() : GameStatus
        +GetCurrentPlayer() : IPlayer

        %% Get Info Player and Hand
        +GetPlayers() : List~IPlayer~
        +GetPlayerHand(IPlayer player) : List~IDomino~
        +GetRemainingPips(IPlayer player) : int

        %% Get Info Board
        +GetBoard() : IBoard
        +GetOpenEndPips() : List~int~
        +GetDrawPileCount() : int
        +CanPlaceDomino(IDomino domino, PlacementSide side) : bool

        %% Bussines Logic Setup (Private)
        -ShuffleDrawPile() : void
        -DealInitialHands() : void
        -DetermineStartingPlayer() : void
        -GetHighestDouble(IPlayer player) : IDomino
        -HasAnyDouble() : bool
        -RedealAllHands() : void

        %% Bussines Logic Turn and Placement (Private)
        -ValidatePlacement(IDomino domino, PlacementSide side) : bool
        -PlaceDomino(IDomino domino, PlacementSide side, PlacementOrientation orientation) : void
        -HasPlayableDomino(IPlayer player) : bool

        %% Bussines Logic Pile and Hand (Private)
        -DrawFromPile() : IDomino
        -AddDominoToHand(IPlayer player, IDomino domino) : void
        -RemoveDominoFromHand(IPlayer player, IDomino domino) : void
        -DrawUntilPlayable(IPlayer player) : void

        %% Bussines Logic Game End and Resolution (Private)
        -CheckGameOver() : bool
        -IsGameBlocked() : bool
        -IsDrawPileEmpty() : bool
        -CalculateRemainingPips(IPlayer player) : int
        -DetermineWinner() : IPlayer
        -EndGame() : void
    }

    <<Enumeration>> GameStatus
    <<Enumeration>> PlacementSide
    <<Enumeration>> PlacementOrientation
    <<Enumeration>> WinCondition
    <<Enumeration>> TurnAction
    <<Interface>> IDomino
    <<Interface>> IPlayer
    <<Interface>> IBoard
    <<Interface>> IDrawPile
```

Full diagram source: `DominoGame/Docs/DominoGame.mmd`

## Gameplay Screenshots

### Input Player

![Input Player](DominoGame/Docs/Images/ss-domino-game-input-player.png)

### Main Gameplay

![Main Gameplay](DominoGame/Docs/Images/ss-domino-game-play-game.png)

### Draw / No Matching Card Scenario

![No Matching Card](DominoGame/Docs/Images/ss-domino-game-play-game-if-not-card-match.png)

### Player Transition Screen

![Player Transition](DominoGame/Docs/Images/ss-domino-game-play-game-when-player-change-transition.png)

## How To Run

1. Restore dependencies

```bash
dotnet restore
```

2. Build solution

```bash
dotnet build CsharpJourney.sln
```

3. Run game

```bash
dotnet run --project DominoGame
```

## Run Unit Tests

```bash
dotnet test DominoGame.Tests
```

## Logging

Runtime logs are saved in:

- `DominoGame/logs/`

This helps me check game flow when debugging (start, turn, draw/skip, game end).

## Learning Notes

Main learning focus in this project:

- Design game domain with clean interface + implementation
- Separate business logic from UI layer
- Write unit tests step by step for important flows
- Add observability with structured logging

---

If you want to discuss this project or give feedback, feel free to open an issue or fork this repository.
