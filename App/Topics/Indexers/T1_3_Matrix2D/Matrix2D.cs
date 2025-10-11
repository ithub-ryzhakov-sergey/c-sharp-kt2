namespace App.Topics.Indexers.T1_3_Matrix2D;

public class Matrix2D
{
    private readonly double[] _data;
    private readonly int _rows;
    private readonly int _cols;

    public Matrix2D(int rows, int cols)
    {
        if (rows <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows), "Number of rows must be greater than 0");
        if (cols <= 0)
            throw new ArgumentOutOfRangeException(nameof(cols), "Number of columns must be greater than 0");

        _rows = rows;
        _cols = cols;
        _data = new double[rows * cols];
    }

    // Свойства для получения размеров матрицы
    public int Rows => _rows;
    public int Cols => _cols;

    // Двумерный индексатор
    public double this[int row, int col]
    {
        get
        {
            ValidateIndices(row, col);
            int index = CalculateIndex(row, col);
            return _data[index];
        }
        set
        {
            ValidateIndices(row, col);
            int index = CalculateIndex(row, col);
            _data[index] = value;
        }
    }

    // Вспомогательный метод для вычисления индекса в одномерном массиве
    private int CalculateIndex(int row, int col)
    {
        return row * _cols + col;
    }

    // Вспомогательный метод для проверки границ
    private void ValidateIndices(int row, int col)
    {
        if (row < 0 || row >= _rows)
            throw new ArgumentOutOfRangeException(nameof(row),
                $"Row index {row} is out of range. Valid range is [0, {_rows - 1}]");

        if (col < 0 || col >= _cols)
            throw new ArgumentOutOfRangeException(nameof(col),
                $"Column index {col} is out of range. Valid range is [0, {_cols - 1}]");
    }

    // Метод для заполнения матрицы одинаковым значением
    public void Fill(double value)
    {
        for (int i = 0; i < _data.Length; i++)
        {
            _data[i] = value;
        }
    }

    // Метод для заполнения матрицы с помощью функции
    public void Fill(Func<int, int, double> filler)
    {
        if (filler == null)
            throw new ArgumentNullException(nameof(filler));

        for (int row = 0; row < _rows; row++)
        {
            for (int col = 0; col < _cols; col++)
            {
                this[row, col] = filler(row, col);
            }
        }
    }

    // Метод для получения строки матрицы
    public double[] GetRow(int row)
    {
        if (row < 0 || row >= _rows)
            throw new ArgumentOutOfRangeException(nameof(row));

        double[] result = new double[_cols];
        for (int col = 0; col < _cols; col++)
        {
            result[col] = this[row, col];
        }
        return result;
    }

    // Метод для получения столбца матрицы
    public double[] GetColumn(int col)
    {
        if (col < 0 || col >= _cols)
            throw new ArgumentOutOfRangeException(nameof(col));

        double[] result = new double[_rows];
        for (int row = 0; row < _rows; row++)
        {
            result[row] = this[row, col];
        }
        return result;
    }

    // Метод для создания единичной матрицы (только для квадратных матриц)
    public static Matrix2D Identity(int size)
    {
        if (size <= 0)
            throw new ArgumentOutOfRangeException(nameof(size), "Size must be greater than 0");

        var matrix = new Matrix2D(size, size);
        for (int i = 0; i < size; i++)
        {
            matrix[i, i] = 1.0;
        }
        return matrix;
    }

    // Метод для создания матрицы из двумерного массива
    public static Matrix2D FromArray(double[,] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));

        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        var matrix = new Matrix2D(rows, cols);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                matrix[row, col] = array[row, col];
            }
        }
        return matrix;
    }

    // Переопределение ToString для красивого вывода
    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Matrix {_rows}x{_cols}:");

        for (int row = 0; row < _rows; row++)
        {
            sb.Append("[ ");
            for (int col = 0; col < _cols; col++)
            {
                sb.Append(this[row, col].ToString("F2").PadLeft(8));
                if (col < _cols - 1)
                    sb.Append(", ");
            }
            sb.AppendLine(" ]");
        }

        return sb.ToString();
    }

    // Дополнительные свойства
    public bool IsSquare => _rows == _cols;
    public int TotalElements => _data.Length;
}
