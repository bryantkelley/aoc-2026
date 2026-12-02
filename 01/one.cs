try
{
    List<(int ID, int Count)> values = new List<(int ID, int Count)>();
    foreach (string line in File.ReadLines("input.txt"))
    {
        int id = Int32.Parse(line);
        int index = values.FindIndex(delegate ((int ID, int Count) value)
        {
            if (value.ID == id)
            {
                return true;
            }
            return false;
        });
        if (index == -1)
        {
            var value = (ID: id, Count: 0);
            values.Add(value);
        }
        else
        {
            var value = (ID: id, Count: values[index].Count + 1);
            values[index] = value;
        }

    }
    values.Sort(delegate ((int ID, int Count) a, (int ID, int Count) b)
    {
        return b.Count - a.Count;
    });
    int part1Result = values[0].ID * values[1].ID * values[2].ID;
    int part2Result = values[values.Count - 1].ID * values[values.Count - 2].ID * values[values.Count - 3].ID;
    Console.WriteLine($"P1: {part1Result} P2: {part2Result}");
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}
