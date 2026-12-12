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

var result = top
    .Aggregate((x, y) => x * y)
;

Console.WriteLine(result);
