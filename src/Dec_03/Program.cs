var inputDir = Path.Combine(AppContext.BaseDirectory, "inputs");

var files = Directory
    .EnumerateFiles(inputDir, "*.txt")
    .Where(file => Path.GetFileName(file) != "puzzle.txt")
    .Order();

foreach (var file in files)
{
    Console.WriteLine($"{Path.GetFileName(file)}:");
    var lines = File.ReadAllLines(file);

    var grid = new char[lines.Length, lines[0].Length];

    for (var row = 0; row < grid.GetLength(0); row++)
    {
        for (var col = 0; col < grid.GetLength(1); col++)
        {
            // grid[row, col] = lines[row][col];
            Console.Write(lines[row][col]);
        }
        Console.WriteLine();
    }

    Console.WriteLine();

    // Console.WriteLine($"{Path.GetFileName(file)}: {grid.GetLength(0)} x {grid.GetLength(1)}");
}
