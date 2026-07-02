using DominoGame.Entities;
using DominoGame.Interfaces;
using DominoGame.Services;
using DominoGame.UI;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/domino.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

Log.Information("Game Domino dimulai");

List<string> names = ConsoleUi.AskPlayerNames();

List<IPlayer> players = new List<IPlayer>();
foreach (string name in names)
{
    players.Add(new Player(name));
}

List<IDomino> dominoes = new List<IDomino>();
for (int left = 0; left <= 12; left++)
{
    for (int right = left; right <= 12; right++)
    {
        dominoes.Add(new Domino(left, right));
    }
}

List<IDomino> boardInit = new List<IDomino>();

IDrawPile drawPile = new DrawPile(dominoes);
IBoard board = new Board(boardInit);
GameLogic game = new GameLogic(players, drawPile, board);
ConsoleUi ui = new ConsoleUi(game);

game.StartGame();
ui.Run();

Log.Information("Game Domino selesai");
Log.CloseAndFlush();