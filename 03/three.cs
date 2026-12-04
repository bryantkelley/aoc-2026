try
{
    var field = new List<string>(File.ReadLines("input.txt"));

    int rowLength = field[0].Length;
    int colLength = field.Count;
    int untiltedSquares = 0;
    int tiltedSquares = 0;

    for (int i = 0; i < colLength - 1; i++)
    {
        for (int j = 0; j < rowLength - 1; j++)
        {
            if (field[i][j] == '#')
            {
                for (int k = 1; k < colLength - i; k++)
                {
                    for (int m = 1; m < rowLength - j; m++)
                    {
                        // Untilted squares
                        if (k == m && field[i][j + m] == '#' && field[i + k][j + m] == '#' && field[i + k][j] == '#')
                        {
                            untiltedSquares++;
                        }
                        // Squares with a 45 degree tilt
                        if (k == m && j - m >= 0 && i + 2 * k < colLength && field[i + k][j + m] == '#'
                            && field[i + 2 * k][j] == '#' && field[i + k][j - m] == '#')
                        {
                            tiltedSquares++;
                        }
                        // All other tilted squares
                        if (k != m && j - k >= 0 && i + k + m < colLength && j - k + m >= 0 && j - k + m < rowLength && i + m < colLength
                            && field[i + k][j + m] == '#' && field[i + k + m][j - k + m] == '#' && field[i + m][j - k] == '#')
                        {
                            tiltedSquares++;
                        }
                    }
                }
            }
        }
    }

    int part1Result = untiltedSquares;
    int part2Result = untiltedSquares + tiltedSquares;
    Console.WriteLine($"P1: {part1Result} P2: {part2Result}");
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}
