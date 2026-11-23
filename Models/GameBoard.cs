namespace ConnectFour;

public record Move(int Number, byte Player, int Row, int Column);

public class GameBoard
{
    public const int Rows = 6;
    public const int Columns = 7;

    public byte[,] Cells { get; private set; } = new byte[Rows, Columns];
    public byte CurrentPlayer { get; private set; } = 1;
    public byte Winner { get; private set; } = 0;
    public List<Move> Moves { get; } = new();

    public bool IsDraw => Winner == 0 && Moves.Count == Rows * Columns;
    public bool IsOver => Winner != 0 || IsDraw;

    public bool IsColumnFull(int column) => Cells[0, column] != 0;

    public int PlayPiece(int column)
    {
        if (IsOver || column < 0 || column >= Columns || IsColumnFull(column))
            return -1;

        int row = Rows - 1;
        while (Cells[row, column] != 0) row--;

        Cells[row, column] = CurrentPlayer;
        Moves.Add(new Move(Moves.Count + 1, CurrentPlayer, row, column));

        if (CheckForWin(row, column))
            Winner = CurrentPlayer;
        else
            CurrentPlayer = (byte)(CurrentPlayer == 1 ? 2 : 1);

        return row;
    }

    public void Reset()
    {
        Cells = new byte[Rows, Columns];
        Moves.Clear();
        CurrentPlayer = 1;
        Winner = 0;
    }

    private bool CheckForWin(int row, int col)
    {
        (int dr, int dc)[] directions = { (0, 1), (1, 0), (1, 1), (1, -1) };
        byte player = Cells[row, col];

        foreach (var (dr, dc) in directions)
        {
            int count = 1 + CountInDirection(row, col, dr, dc, player)
                          + CountInDirection(row, col, -dr, -dc, player);
            if (count >= 4) return true;
        }
        return false;
    }

    private int CountInDirection(int row, int col, int dr, int dc, byte player)
    {
        int count = 0;
        int r = row + dr, c = col + dc;
        while (r >= 0 && r < Rows && c >= 0 && c < Columns && Cells[r, c] == player)
        {
            count++;
            r += dr;
            c += dc;
        }
        return count;
    }
}