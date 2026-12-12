var lines = File.ReadAllLines("input.txt");
var occurrences = new Dictionary<int, int>();

foreach (var line in lines)
{
    var val = Convert.ToInt32(line);

    if (occurrences.TryGetValue(val, out var counter))
        occurrences[val] = counter + 1;
    else
        occurrences.Add(val, 1);
}

var top = occurrences
    .OrderByDescending(x => x.Value)
    .Select(x => x.Key)
    .Take(3)
;

var bottom = occurrences
    .OrderBy(x => x.Value)
    .Select(x => x.Key)
    .Take(3)
;

var part1 = top.Aggregate((x, y) => x * y);
var part2 = bottom.Aggregate((x, y) => x * y);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");
