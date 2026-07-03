using DominoGame.Entities;
using DominoGame.Enums;
using DominoGame.Interfaces;
using DominoGame.Services;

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



}