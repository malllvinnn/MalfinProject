using DominoGame.Entities;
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

    [Test]
    // method yang akan ditest
}