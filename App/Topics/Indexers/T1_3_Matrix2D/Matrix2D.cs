namespace App.Topics.Indexers.T1_3_Matrix2D;

public class Matrix2D
{
    private readonly double[] _data;

    public int Rows { get; }
    public int Cols { get; }

    public Matrix2D(int rows, int cols)
    {
        if (rows <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows), "Number of rows must be greater than 0.");
        if (cols <= 0)
            throw new ArgumentOutOfRangeException(nameof(cols), "Number of columns must be greater than 0.");

        Rows = rows;
        Cols = cols;
        _data = new double[rows * cols];
    }

    public double this[int row, int col]
    {
        get
        {
            ValidateIndices(row, col);
            int index = row * Cols + col;
            return _data[index];
        }
        set
        {
            ValidateIndices(row, col);
            int index = row * Cols + col;
            _data[index] = value;
        }
    }

    private void ValidateIndices(int row, int col)
    {
        if (row < 0 || row >= Rows)
            throw new ArgumentOutOfRangeException(nameof(row), $"Row index must be between 0 and {Rows - 1}.");
        if (col < 0 || col >= Cols)
            throw new ArgumentOutOfRangeException(nameof(col), $"Column index must be between 0 and {Cols - 1}.");
    }
}