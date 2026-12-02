try
{
    using StreamReader reader = new("input.txt");
    char[] program = (reader.ReadLine() ?? "").ToCharArray();
    string waypointsPart1 = "roygbv";
    string waypointsPart2 = "rvbgyo";

    int GetDistance(char[] instructions) {
    int totalDistance = 0;
    int lastWaypointIndex = 0;
        foreach (char waypoint in instructions)
        {
            int index = waypointsPart1.IndexOf(waypoint);

            if (index == lastWaypointIndex)
            {
                totalDistance += 6;
            }
            else if (index > lastWaypointIndex)
            {
                totalDistance += index - lastWaypointIndex;
            }
            else
            {
                totalDistance += 6 - lastWaypointIndex + index;
            }

            lastWaypointIndex = index;
        }
        return totalDistance;
    }

    int part1Result = GetDistance(program);

    program.Sort(delegate (char a, char b)
    {
        return waypointsPart2.IndexOf(a) - waypointsPart2.IndexOf(b);
    });

    Console.WriteLine(program);

    int part2Result = GetDistance(program);
    Console.WriteLine($"P1: {part1Result} P2: {part2Result}");
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}
