using DominoGame.Enums;
using DominoGame.Interfaces;
using Serilog;

namespace DominoGame.Services;

public class GameLogic
{
    private readonly Dictionary<IPlayer, List<IDomino>> _hands;
    private List<IPlayer> _players;
    private IBoard _board;
    private IPlayer? _winner;
    private readonly IDrawPile _drawPile;
    private int _currentPlayerIndex;
    private int _consecutiveSkips;
    private GameStatus _gameStatus;
    private WinCondition _winCondition;

    public event EventHandler? TurnChanged;
    public event EventHandler? GameEnded;

    public GameLogic(List<IPlayer> players, IDrawPile drawPile, IBoard board)
    {
        _players = players;
        _drawPile = drawPile;
        _board = board;
        _hands = new Dictionary<IPlayer, List<IDomino>>();
    }

    public void StartGame()
    {
        if (_players.Count < 2 || _players.Count > 8)
        {
            Log.Warning(
                "Gagal memulai: jumlah pemain {Count} tidak valid (harus 2-8)",
                _players.Count
            );
            _gameStatus = GameStatus.NotStarted;
            return;
        }

        ShuffleDrawPile();
        DealInitialHands();

        while (HasAnyDouble() == false)
        {
            RedealAllHands();
        }

        DetermineStartingPlayer();

        _gameStatus = GameStatus.InProgress;
        _consecutiveSkips = 0;

        Log.Information(
            "Game dimulai dengan {Count} pemain. Pembuka: {Player}",
            _players.Count,
            GetCurrentPlayer().Name
        );

        TurnChanged?.Invoke(this, EventArgs.Empty);
    }

    public IPlayer? GetWinner()
    {
        return _winner;
    }

    public WinCondition GetWinConditions()
    {
        return _winCondition;
    }

    public TurnAction PlayTurn(
        IPlayer player,
        IDomino domino,
        PlacementSide side,
        PlacementOrientation orientation
    )
    {
        if (!ValidatePlacement(domino, side))
        {
            Log.Warning(
                "Pemain {Player} mencoba menempatkan domino [{LeftPips}|{RightPips}] di sisi {Side} yang tidak valid. OpenEnd L:{LeftOpenEnd} R:{RightOpenEnd}",
                player.Name,
                domino.LeftPips,
                domino.RightPips,
                side,
                _board.LeftOpenEnd,
                _board.RightOpenEnd
            );
            return TurnAction.PlayDomino;
        }

        PlaceDomino(domino, side, orientation);
        RemoveDominoFromHand(player, domino);

        _consecutiveSkips = 0;

        Log.Information(
            "Pemain {Player} memainkan domino [{LeftPips}|{RightPips}] di sisi {Side}. Sisa kartu: {HandCount}. OpenEnd L:{LeftOpenEnd} R:{RightOpenEnd}",
            player.Name,
            domino.LeftPips,
            domino.RightPips,
            side,
            _hands[player].Count,
            _board.LeftOpenEnd,
            _board.RightOpenEnd
        );

        if (CheckGameOver())
        {
            EndGame();
            return TurnAction.PlayDomino;
        }

        AdvanceTurn();

        return TurnAction.PlayDomino;
    }

    public void DrawCard(IPlayer player)
    {
        int handCountBefore = _hands[player].Count;
        int drawPileBefore = _drawPile.Dominoes.Count;

        Log.Information(
            "Pemain {Player} mulai draw. Kartu di tangan: {HandCountBefore}, draw pile: {DrawPileBefore}",
            player.Name,
            handCountBefore,
            drawPileBefore
        );

        DrawUntilPlayable(player);

        int handCountAfter = _hands[player].Count;
        int drawnCount = handCountAfter - handCountBefore;

        if (HasPlayableDomino(player))
        {
            Log.Information(
                "Pemain {Player} selesai draw. Menarik {DrawnCount} kartu dan sekarang bisa bermain. Kartu di tangan: {HandCountAfter}",
                player.Name,
                drawnCount,
                handCountAfter
            );
            return;
        }

        Log.Information(
            "Pemain {Player} selesai draw. Menarik {DrawnCount} kartu tetapi tetap tidak bisa bermain.",
            player.Name,
            drawnCount
        );

        _consecutiveSkips++;

        if (IsGameBlocked())
        {
            Log.Warning(
                "Game blocked setelah {ConsecutiveSkips} skip beruntun (jumlah pemain: {PlayerCount}). Draw pile tersisa {DrawPileCount}",
                _consecutiveSkips,
                _players.Count,
                _drawPile.Dominoes.Count
            );
            EndGame();
            return;
        }

        AdvanceTurn();
    }

    public void AdvanceTurn()
    {
        IPlayer previousPlayer = _players[_currentPlayerIndex];
        _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;

        Log.Debug(
            "Giliran berpindah dari {PreviousPlayer} ke {CurrentPlayer}",
            previousPlayer.Name,
            _players[_currentPlayerIndex].Name
        );

        TurnChanged?.Invoke(this, EventArgs.Empty);
    }

    public GameStatus GetStatus()
    {
        return _gameStatus;
    }

    public IPlayer GetCurrentPlayer()
    {
        return _players[_currentPlayerIndex];
    }

    public List<IPlayer> GetPlayers()
    {
        return _players;
    }

    public List<IDomino> GetPlayerHands(IPlayer player)
    {
        return _hands[player];
    }

    public int GetRemainingPips(IPlayer player)
    {
        return CalculateRemainingPips(player);
    }

    public bool CanPlayerPlay(IPlayer player)
    {
        return HasPlayableDomino(player);
    }

    public IBoard GetBoard()
    {
        return _board;
    }

    public List<int> GetOpenEndPips()
    {
        if (_board.BoardDominoes.Count == 0)
        {
            List<int> emptyPips = new List<int>();

            return emptyPips;
        }

        List<int> openEndPips = new List<int>();

        openEndPips.Add(_board.LeftOpenEnd);
        openEndPips.Add(_board.RightOpenEnd);

        return openEndPips;
    }

    public bool CanPlaceDomino(IDomino domino, PlacementSide side)
    {
        return ValidatePlacement(domino, side);
    }

    public int GetDrawPileCount()
    {
        int drawPileCount = _drawPile.Dominoes.Count;

        return drawPileCount;
    }

    private void ShuffleDrawPile()
    {
        List<IDomino> dominoes = _drawPile.Dominoes;
        Random random = new Random();

        for (int i = dominoes.Count - 1; i > 0; i--)
        {
            int randomIndex = random.Next(i + 1);
            (dominoes[i], dominoes[randomIndex]) = (dominoes[randomIndex], dominoes[i]);
        }
    }

    private void DealInitialHands()
    {
        const int cardsPerPlayer = 7;

        foreach (IPlayer player in _players)
        {
            _hands[player] = new List<IDomino>();

            for (int i = 0; i < cardsPerPlayer; i++)
            {
                IDomino? domino = DrawFromPile();

                if (domino != null)
                {
                    AddDominoToHand(player, domino);
                }
            }
        }
    }

    private void DetermineStartingPlayer()
    {
        int startingPlayerIndex = -1;
        IDomino? highestOverall = null;

        for (int i = 0; i < _players.Count; i++)
        {
            IDomino? playerDouble = GetHighestDouble(_players[i]);

            if (playerDouble == null)
            {
                continue;
            }

            if (highestOverall == null || playerDouble.LeftPips > highestOverall.LeftPips)
            {
                highestOverall = playerDouble;
                startingPlayerIndex = i;
            }
        }

        _currentPlayerIndex = startingPlayerIndex;
    }

    private IDomino? GetHighestDouble(IPlayer player)
    {
        IDomino? highestDomino = null;

        foreach (IDomino domino in _hands[player])
        {
            if (domino.IsDouble)
            {
                if (highestDomino == null || domino.LeftPips > highestDomino.LeftPips)
                {
                    highestDomino = domino;
                }
            }
        }

        return highestDomino;
    }

    private bool HasAnyDouble()
    {
        foreach (IPlayer player in _players)
        {
            foreach (IDomino domino in _hands[player])
            {
                if (domino.IsDouble)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void RedealAllHands()
    {
        foreach (IPlayer player in _players)
        {
            _drawPile.Dominoes.AddRange(_hands[player]);
        }

        ShuffleDrawPile();
        DealInitialHands();
    }

    private bool ValidatePlacement(IDomino domino, PlacementSide side)
    {
        if (_board.BoardDominoes.Count == 0)
        {
            return true;
        }

        int openEnd = side == PlacementSide.Left ? _board.LeftOpenEnd : _board.RightOpenEnd;
        bool isMatchingLeftAndRightOpenEnd = domino.LeftPips == openEnd || domino.RightPips == openEnd;

        return isMatchingLeftAndRightOpenEnd;
    }

    private void PlaceDomino(
        IDomino domino,
        PlacementSide side,
        PlacementOrientation orientation)
    {
        if (_board.BoardDominoes.Count == 0)
        {
            _board.BoardDominoes.Add(domino);
            _board.LeftOpenEnd = domino.LeftPips;
            _board.RightOpenEnd = domino.RightPips;

            return;
        }

        if (side == PlacementSide.Left)
        {
            int openEnd = _board.LeftOpenEnd;
            int newEnd;

            if (domino.RightPips == openEnd)
            {
                newEnd = domino.LeftPips;
            }
            else
            {
                newEnd = domino.RightPips;
            }

            _board.LeftOpenEnd = newEnd;
            _board.BoardDominoes.Insert(0, domino);
        }
        else
        {
            int openEnd = _board.RightOpenEnd;
            int newEnd;

            if (domino.LeftPips == openEnd)
            {
                newEnd = domino.RightPips;
            }
            else
            {
                newEnd = domino.LeftPips;
            }

            _board.RightOpenEnd = newEnd;
            _board.BoardDominoes.Add(domino);
        }
    }

    private bool HasPlayableDomino(IPlayer player)
    {
        foreach (IDomino domino in _hands[player])
        {
            if (ValidatePlacement(domino, PlacementSide.Left) || ValidatePlacement(domino, PlacementSide.Right))
            {
                return true;
            }
        }

        return false;
    }

    private IDomino? DrawFromPile()
    {
        if (IsDrawPileEmpty())
        {
            return null;
        }

        int lastIndex = _drawPile.Dominoes.Count - 1;
        IDomino drawnDomino = _drawPile.Dominoes[lastIndex];

        _drawPile.Dominoes.RemoveAt(lastIndex);

        return drawnDomino;
    }

    private void AddDominoToHand(IPlayer player, IDomino domino)
    {
        List<IDomino> hand = _hands[player];
        hand.Add(domino);
    }

    private void RemoveDominoFromHand(IPlayer player, IDomino domino)
    {
        List<IDomino> hand = _hands[player];

        hand.Remove(domino);
    }

    private void DrawUntilPlayable(IPlayer player)
    {
        while (!HasPlayableDomino(player) && !IsDrawPileEmpty())
        {
            IDomino? domino = DrawFromPile();

            if (domino != null)
            {
                AddDominoToHand(player, domino);
            }
        }
    }

    private bool CheckGameOver()
    {
        foreach (IPlayer player in _players)
        {
            if (_hands[player].Count == 0)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsGameBlocked()
    {
        bool isBlocked = _consecutiveSkips >= _players.Count;

        return isBlocked;
    }

    private bool IsDrawPileEmpty()
    {
        bool isDrawPileEmpty = _drawPile.Dominoes.Count == 0;

        return isDrawPileEmpty;
    }

    private int CalculateRemainingPips(IPlayer player)
    {
        int totalPips = 0;

        foreach (IDomino domino in _hands[player])
        {
            totalPips += domino.LeftPips + domino.RightPips;
        }

        return totalPips;
    }

    private IPlayer DetermineWinner()
    {
        foreach (IPlayer player in _players)
        {
            if (_hands[player].Count == 0)
            {
                _winCondition = WinCondition.EmptyHand;

                Log.Information(
                    "Pemenang ditentukan berdasarkan EmptyHand: {Winner}",
                    player.Name
                );

                return player;
            }
        }

        _winCondition = WinCondition.FewestPips;
        IPlayer winner = _players[0];
        int lowestPips = CalculateRemainingPips(_players[0]);

        foreach (IPlayer player in _players)
        {
            int pips = CalculateRemainingPips(player);
            if (pips < lowestPips)
            {
                winner = player;
                lowestPips = pips;
            }
        }

        Log.Information(
            "Pemenang ditentukan berdasarkan FewestPips: {Winner} dengan {LowestPips} pip.",
            winner.Name,
            lowestPips
        );

        return winner;
    }

    private void EndGame()
    {
        _gameStatus = GameStatus.Finished;
        _winner = DetermineWinner();

        Log.Information(
            "Game selesai. Pemenang: {Winner}",
            _winner?.Name
        );

        GameEnded?.Invoke(this, EventArgs.Empty);
    }

}