using NUnit.Framework;
using DominoGame.Entities;
using DominoGame.Enums;
using DominoGame.Interfaces;
using DominoGame.Services;
using System.Diagnostics.CodeAnalysis;

[TestFixture]
public class GameLogicTests
{
    private GameLogic _gameLogic;
    private List<IPlayer> _players;
    private IDrawPile _drawPile;
    private IBoard _board;

    [SetUp]
    public void Setup()
    {
        List<IDomino> dominoes = new List<IDomino>()
        {
            new Domino(0, 0),
            new Domino(1, 2),
            new Domino(2, 3),
            new Domino(3, 4),
            new Domino(4, 5),
            new Domino(5, 6),
            new Domino(6, 0),
            new Domino(1, 3),
            new Domino(2, 4),
            new Domino(3, 5),
            new Domino(4, 6),
            new Domino(5, 0),
            new Domino(6, 1),
            new Domino(0, 2),
            new Domino(1, 4),
            new Domino(2, 5),
        };

        List<IDomino> boardInit = new List<IDomino>();

        _players = new List<IPlayer>()
        {
            new Player("Jhon Doe"),
            new Player("Jane Doe")
        };

        _drawPile = new DrawPile(dominoes);
        _board = new Board(boardInit);
        _gameLogic = new GameLogic(_players, _drawPile, _board);
    }

    // StartGame()
    [Test]
    public void StartGame_PlayerCountLessThanTwo_StatusRemainsNotStarted()
    {
        // Arrange
        _players.RemoveAt(1);

        // Act
        _gameLogic.StartGame();

        // Assert
        Assert.That(_gameLogic.GetStatus(), Is.EqualTo(GameStatus.NotStarted), $"Game should not start with less than two players: {_players.Count} players provided.");
    }

    [Test]
    public void StartGame_PlayerCountIsNine_StatusRemainsNotStarted()
    {
        // Arrange
        for (int i = 0; i < 7; i++)
        {
            _players.Add(new Player($"Player {i + 3}"));
        }

        // Act
        _gameLogic.StartGame();

        // Assert
        Assert.That(_gameLogic.GetStatus(), Is.EqualTo(GameStatus.NotStarted), $"Game should not start with nine players: {_players.Count} players provided.");
    }

    [Test]
    public void StartGame_ValidPlayerCount_StatusChangesToInProgress()
    {
        // Act
        _gameLogic.StartGame();

        // Assert
        Assert.That(_gameLogic.GetStatus(), Is.EqualTo(GameStatus.InProgress), "Game should start with valid player count.");
    }

    [Test]
    public void StartGame_ValidPlayerCount_ShufflesDrawPileOrder()
    {
        // Arrange
        List<IDomino> originalOrder = new List<IDomino>(_drawPile.Dominoes);

        // Act
        _gameLogic.StartGame();

        // Assert
        Assert.That(_drawPile.Dominoes, Is.Not.EqualTo(originalOrder), "Draw Pile has been shuffled. Not Equal to the original order.");
    }

    [Test]
    public void StartGame_ValidPlayerCount_DealsSevenDominoesToEachPlayer()
    {
        // Act
        _gameLogic.StartGame();

        // Assert
        foreach (var player in _players)
        {
            var hand = _gameLogic.GetPlayerHands(player);
            Assert.That(hand.Count, Is.EqualTo(7), $"Player {player.Name} should have 7 dominoes in hand.");
        }
    }

    [Test]
    public void StartGame_DrawPileInsufficienForAllPlayers_LastPlayerReceivesFewerThanSevenDominoes()
    {
        // Arrange
        _drawPile.Dominoes.Clear();
        _drawPile.Dominoes.Add(new Domino(0, 0));
        _drawPile.Dominoes.Add(new Domino(1, 2));
        _drawPile.Dominoes.Add(new Domino(2, 3));
        _drawPile.Dominoes.Add(new Domino(3, 4));
        _drawPile.Dominoes.Add(new Domino(4, 5));
        _drawPile.Dominoes.Add(new Domino(5, 6));
        _drawPile.Dominoes.Add(new Domino(6, 1));
        _drawPile.Dominoes.Add(new Domino(1, 3));
        _drawPile.Dominoes.Add(new Domino(2, 4));
        _drawPile.Dominoes.Add(new Domino(3, 5));


        // Act
        _gameLogic.StartGame();

        // Assert
        IPlayer firstPlayer = _players[0];
        IPlayer secondPlayer = _players[1];

        Assert.That(_gameLogic.GetPlayerHands(firstPlayer).Count, Is.EqualTo(7), "First player should still receive full 7 dominoes.");
        Assert.That(_gameLogic.GetPlayerHands(secondPlayer).Count, Is.LessThan(7), "Second player should receive fewer than 7 dominoes due to insufficient draw pile.");
    }

    [Test, Timeout(5000)]
    public void StartGame_ValidPlayerCount_AtLeastOnePlayerHasDoubleAfterDealing()
    {
        // Act
        _gameLogic.StartGame();

        // Assert
        bool anyDoubleHasDouble = false;

        foreach (IPlayer player in _players)
        {
            List<IDomino> hand = _gameLogic.GetPlayerHands(player);

            foreach (IDomino domino in hand)
            {
                if (domino.IsDouble)
                {
                    anyDoubleHasDouble = true;
                    break;
                }
            }

            if (anyDoubleHasDouble)
            {
                break;
            }
        }

        Assert.That(anyDoubleHasDouble, Is.True, "At least one player must have a double domino after initial dealing completes.");
    }

    [Test]
    public void StartGame_ValidPlayerCount_CurrentPlayerIndexIsWithinValidRange()
    {
        // Act
        _gameLogic.StartGame();

        // Assert
        IPlayer currentPlayer = _gameLogic.GetCurrentPlayer();
        bool isValidPlayer = _players.Contains(currentPlayer);

        Assert.That(isValidPlayer, Is.True, "Starting player must be one of the registered players.");
    }

    // GetWinner()
    [Test]
    public void GetWinner_BeforeGameEnds_ReturnsNull()
    {
        // Act
        IPlayer? winner = _gameLogic.GetWinner();

        // Assert
        Assert.That(winner, Is.Null, "Winner should be null before the game ends.");
    }

    [Test]
    public void GetWinConditions_BeforeGameEnds_ReturnsDefaultValues()
    {
        // Act
        WinCondition winCondition = _gameLogic.GetWinConditions();

        // Assert
        Assert.That(winCondition, Is.EqualTo(default(WinCondition)), "Win condition should be the default enum value before the game ends.");
    }

    // PlayTurn()
    [Test]
    public void PlayTurn_ValidPlacement_DominoAppearsOnBoard()
    {
        // Arrange
        _gameLogic.StartGame();

        IPlayer player = _gameLogic.GetCurrentPlayer();
        List<IDomino> hand = _gameLogic.GetPlayerHands(player);
        IDomino domino = hand[0];

        // Act
        _gameLogic.PlayTurn(player, domino, PlacementSide.Right, PlacementOrientation.Horizontal);

        // Assert
        Assert.That(_board.BoardDominoes.Contains(domino), Is.True, "Domino should be added to the board.");
    }

    [Test]
    public void PlayTurn_InvalidPlacement_BoardRemainsUnchanged()
    {
        // Arrange
        _board.BoardDominoes.Add(new Domino(2, 2));
        _board.LeftOpenEnd = 2;
        _board.RightOpenEnd = 2;

        IPlayer player = _players[0];
        IDomino nonMatchingDomino = new Domino(4, 6);

        int countBefore = _board.BoardDominoes.Count;

        // Act
        _gameLogic.PlayTurn(player, nonMatchingDomino, PlacementSide.Right, PlacementOrientation.Horizontal);

        // Assert
        Assert.That(_board.BoardDominoes.Count, Is.EqualTo(countBefore), "Board should remain unchanged when placement is invalid.");
    }

    [Test]
    public void PlayTurn_ValidPlacement_DominoRemovedFromPlayerHand()
    {
        // Arrange
        _gameLogic.StartGame();

        IPlayer player = _gameLogic.GetCurrentPlayer();
        List<IDomino> hand = _gameLogic.GetPlayerHands(player);
        IDomino domino = hand[0];

        int handCountBefore = hand.Count;

        // Act
        _gameLogic.PlayTurn(player, domino, PlacementSide.Right, PlacementOrientation.Horizontal);

        // Assert
        Assert.That(_gameLogic.GetPlayerHands(player).Count, Is.EqualTo(handCountBefore - 1), "Domino should be removed from player's hand after being played.");
        Assert.That(_gameLogic.GetPlayerHands(player).Contains(domino), Is.False, "The specific domino played should no longer be in player's hand.");
    }

    [Test]
    public void PlayTurn_ValidPlacement_AdvancesToNextPlayer()
    {
        // Arrange
        _gameLogic.StartGame();

        IPlayer firstPlayer = _gameLogic.GetCurrentPlayer();
        List<IDomino> hand = _gameLogic.GetPlayerHands(firstPlayer);
        IDomino domino = hand[0];

        // Act
        _gameLogic.PlayTurn(firstPlayer, domino, PlacementSide.Right, PlacementOrientation.Horizontal);

        // Assert
        IPlayer nextPlayer = _gameLogic.GetCurrentPlayer();

        Assert.That(nextPlayer, Is.Not.EqualTo(firstPlayer), "Turn should advance to a different player after a valid play.");
    }

    // DrawPile()
    [Test]
    public void DrawCard_DrawPileHasPlayableDomino_HandCountIncreases()
    {
        // Arrange
        _gameLogic.StartGame();

        IPlayer player = _gameLogic.GetCurrentPlayer();

        _board.BoardDominoes.Add(new Domino(0, 0));
        _board.LeftOpenEnd = 99;
        _board.RightOpenEnd = 99;

        int handCountBefore = _gameLogic.GetPlayerHands(player).Count;

        _drawPile.Dominoes.Clear();
        _drawPile.Dominoes.Add(new Domino(1, 2));

        // Act
        _gameLogic.DrawCard(player);

        // Assert
        Assert.That(_gameLogic.GetPlayerHands(player).Count, Is.GreaterThan(handCountBefore), "Player should draw exactly one card when no playable domino exists and pile has cards.");
    }

    [Test]
    public void DrawCard_DrawPileEmpty_HandCountUnchanged()
    {
        // Arrange
        _gameLogic.StartGame();

        IPlayer player = _gameLogic.GetCurrentPlayer();
        _drawPile.Dominoes.Clear();

        int handCountBefore = _gameLogic.GetPlayerHands(player).Count;

        // Act
        _gameLogic.DrawCard(player);

        // Assert
        Assert.That(_gameLogic.GetPlayerHands(player).Count, Is.EqualTo(handCountBefore), "Hand count should not change when draw pile is empty.");
    }

    [Test, Timeout(5000)]
    public void DrawCard_AllPlayersConsecutivelyBlocked_TriggersGameOver()
    {
        // Arrange
        _gameLogic.StartGame();

        _board.BoardDominoes.Add(new Domino(0, 0));
        _board.LeftOpenEnd = 99;
        _board.RightOpenEnd = 99;

        _drawPile.Dominoes.Clear();

        // Act
        IPlayer firstPlayer = _gameLogic.GetCurrentPlayer();
        _gameLogic.DrawCard(firstPlayer);

        IPlayer secondPlayer = _gameLogic.GetCurrentPlayer();
        _gameLogic.DrawCard(secondPlayer);

        // Assert
        Assert.That(_gameLogic.GetStatus(), Is.EqualTo(GameStatus.Finished), "Game should end when all players are consecutively blocked.");
    }

    [Test]
    public void GetCurrentPlayer_AfterStartGame_ReturnsPlayerWithinRegisteredList()
    {
        // Arrange
        _gameLogic.StartGame();

        // Act
        IPlayer currentPlayer = _gameLogic.GetCurrentPlayer();

        // Assert
        Assert.That(_players.Contains(currentPlayer), Is.True, "GetCurrentPlayer should return a valid registered player.");
    }

    [Test]
    public void GetCurrentPlayer_AfterStartGame_ReturnsNotPlayerWithinRegisteredList()
    {
        // Arrange
        _gameLogic.StartGame();

        // Act
        IPlayer fakeCurrentPlayer = new Player("Fake Player");
        IPlayer currentPlayer = _gameLogic.GetCurrentPlayer();

        // Assert
        Assert.That(currentPlayer, Is.Not.EqualTo(fakeCurrentPlayer), "GetCurrentPlayer should return a valid registered player.");
    }

    [Test]
    public void GetPlayers_AfterStartGame_ReturnsRegisteredPlayers()
    {
        // Arrange
        _gameLogic.StartGame();

        // Act
        List<IPlayer> players = _gameLogic.GetPlayers();

        // Assert
        Assert.That(players, Is.EqualTo(_players), "GetPlayers should return the same players registered at construction.");
    }

    [Test]
    public void GetPlayers_AfterStartGame_ReturnsNotRegisteredPlayers()
    {
        // Arrange
        _gameLogic.StartGame();

        // Act
        List<IPlayer> fakePlayers = new List<IPlayer>()
        {
            new Player("Jhon Fake"),
            new Player("Jane Fake")
        };

        List<IPlayer> players = _gameLogic.GetPlayers();

        // Assert
        Assert.That(players, Is.Not.EqualTo(fakePlayers), "GetPlayers should not return players that were not registered at construction.");
    }

    [Test]
    public void GetRemainingPips_PlayerHasKnownDominoes_ReturnsSumOfAllPips()
    {
        // Arrange
        _gameLogic.StartGame();

        IPlayer player = _gameLogic.GetCurrentPlayer();

        _board.BoardDominoes.Add(new Domino(0, 0));
        _board.LeftOpenEnd = 99;
        _board.RightOpenEnd = 99;

        int pipsBeforeDraw = _gameLogic.GetRemainingPips(player);

        _drawPile.Dominoes.Clear();
        _drawPile.Dominoes.Add(new Domino(4, 6)); // total pip = 10

        // Act
        _gameLogic.DrawCard(player);
        int remainingPipsAfter = _gameLogic.GetRemainingPips(player);

        // Assert
        Assert.That(remainingPipsAfter, Is.EqualTo(pipsBeforeDraw + 10), "Remaining pips should increase by the pip value of the newly drawn domino.");
    }
}