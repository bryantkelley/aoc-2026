try
{
    // get line length
    // get total lines
    // check for every square by checking potential top left corners for matching corners
    //   check from line length - 1 - current index in line

    var field = new List<string>(File.ReadLines("input.txt"));

    int rowLength = field[0].Length;
    int colLength = field.Count;
    int squareCountPart1 = 0;
    // int squareCountPart2 = 0;

    // Loop over every row except for the last one which cannot contain any new squares
    for (int i = 0; i < colLength - 1; i++) {
        // Loop over every col except for the last one which cannot contain any new squares
        for (int j = 0; j < rowLength - 1; j++)
        {
            if (field[i][j] == '#') {
                // Loop over every possible size square checking each corner
                for (int k = 1; k < rowLength - j && k < colLength - i; k++)
                {
                    if (field[i + k][j] == '#' && field[i][j + k] == '#' && field[i + k][j + k] == '#')
                    {
                        squareCountPart1++;
                    }
                }

                // Part 2 WIP
                // for (int k = 1; k < rowLength - j && k < colLength - i; k++)
                // {
                //     for (int m = 1; m < k; m++) {
                //         if (field[i+k][j] == '#' && field[i][j+k] == '#' && field[i+k][j+k] == '#') {
                //             squareCountPart2++;
                //         }
                //     }
                // }
            }
        }
    }

    int part1Result = squareCountPart1;
    int part2Result = 0;
    Console.WriteLine($"P1: {part1Result} P2: {part2Result}");
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}
