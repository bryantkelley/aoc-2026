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
    int result = values[0].ID * values[1].ID * values[2].ID;
    Console.WriteLine(result);
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}
