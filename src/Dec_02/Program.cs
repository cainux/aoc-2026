var lookup = new Dictionary<char, Dictionary<char, int>>();

lookup.Add('r', new Dictionary<char, int>(){
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
        { 'r', 6 },
    });

lookup.Add('o', new Dictionary<char, int>(){
        { 'y', 1 },
        { 'g', 2 },
        { 'b', 3 },
        { 'v', 4 },
        { 'r', 5 },
        { 'o', 6 },
    });

lookup.Add('y', new Dictionary<char, int>(){
        { 'g', 1 },
        { 'b', 2 },
        { 'v', 3 },
        { 'r', 4 },
        { 'o', 5 },
        { 'y', 6 },
    });

lookup.Add('g', new Dictionary<char, int>(){
        { 'b', 1 },
        { 'v', 2 },
        { 'r', 3 },
        { 'o', 4 },
        { 'y', 5 },
        { 'g', 6 },
    });

lookup.Add('b', new Dictionary<char, int>(){
        { 'v', 1 },
        { 'r', 2 },
        { 'o', 3 },
        { 'y', 4 },
        { 'g', 5 },
        { 'b', 6 },
    });

lookup.Add('v', new Dictionary<char, int>(){
        { 'r', 1 },
        { 'o', 2 },
        { 'y', 3 },
        { 'g', 4 },
        { 'b', 5 },
        { 'v', 6 },
    });

Part2();

void Part1()
{

    var tests = new string[]
    {
        "roygbv",
        "vbgyor",
        "vvvvvv",
        "oroyoooyooroooryoyyrryryyoyoyovvrroooggogyygvooyyvgogoyvrogogooryvygyvoovogoygorogoggoovyyvgryryvovroooyvyoorvgyogryyyoyyvvogvgyoyyoogvgroyoyogyroogovyoogooyrvoggyrgyrgygyyrgogovggyovoooovrgvooogovoooyyvyovvyoroyygvrororrvoovovyryovoooyygoyvgggyyrvyoyvyoogovyyryrvgyyoovovoroooyovoyrovryyvoogooyggyvgryyvoyrgoyogvoovvgygryvyoyvoyoogygvryoogyoryyygoygvyvvoyyoyooryyovorvorooyoyoyooorvooogooryygygoooyvogovyovyooygrroyorvryvooyroyvgoyovyvygorrrvvgooygyyyyvvoogovyyyoyyrvvyyvyoyroorgyoyovyoovyvvogyyyyoyogvovrvgyryvooyvyyovgoroyvyooovoyvyyorvrroyryvyyoooovogyvvvoggyorovooyyovyrgyvyvyyvyyyoovoovrgooooovorvyyyooorroogggyyygoyoygyyvgyygyrovygyvorroovvooooooyyvyvoygryrogvoyvvoovgoyoyovvorooyovoyoyovyvyovrogogrooyvvgyvoyyyrgyrovrovgooyorygvoyooyoovygyroryvyovrooyvooyyrvrorvogyyoorgyvvyyyoryyrrygvrvovyvvroyoggvyrrovggggyyoogooggovyooyoroyyrvroyoovoyorogvyvyoryyroooogogyogyovogryygovroyvgoorryyvgygyoygoog",
    };

    foreach (var test in tests)
    {
        Console.WriteLine($"{test}: {Measure(test)}");
    }
}

void Part2()
{
    var tests = new string[]
    {
        "vrvbvg",
        "groovyyoyo",
        "roygbvroygbvroygbv",
        "oroyoooyooroooryoyyrryryyoyoyovvrroooggogyygvooyyvgogoyvrogogooryvygyvoovogoygorogoggoovyyvgryryvovroooyvyoorvgyogryyyoyyvvogvgyoyyoogvgroyoyogyroogovyoogooyrvoggyrgyrgygyyrgogovggyovoooovrgvooogovoooyyvyovvyoroyygvrororrvoovovyryovoooyygoyvgggyyrvyoyvyoogovyyryrvgyyoovovoroooyovoyrovryyvoogooyggyvgryyvoyrgoyogvoovvgygryvyoyvoyoogygvryoogyoryyygoygvyvvoyyoyooryyovorvorooyoyoyooorvooogooryygygoooyvogovyovyooygrroyorvryvooyroyvgoyovyvygorrrvvgooygyyyyvvoogovyyyoyyrvvyyvyoyroorgyoyovyoovyvvogyyyyoyogvovrvgyryvooyvyyovgoroyvyooovoyvyyorvrroyryvyyoooovogyvvvoggyorovooyyovyrgyvyvyyvyyyoovoovrgooooovorvyyyooorroogggyyygoyoygyyvgyygyrovygyvorroovvooooooyyvyvoygryrogvoyvvoovgoyoyovvorooyovoyoyovyvyovrogogrooyvvgyvoyyyrgyrovrovgooyorygvoyooyoovygyroryvyovrooyvooyyrvrorvogyyoorgyvvyyyoryyrrygvrvovyvvroyoggvyrrovggggyyoogooggovyooyoroyyrvroyoovoyorogvyvyoryyroooogogyogyovogryygovroyvgoorryyvgygyoygoog",
    };

    foreach (var test in tests)
    {
        Furthest(test);
    }
}

void Furthest(string program)
{
    var current = lookup['r'];
    var distance = 0;
    var instructions = program.Select(x => x).ToList();
    var rearranged = new System.Text.StringBuilder();

    while (instructions.Count > 0)
    {
        // There's always 6 items
        for (var r = 6; r >= 1; r--)
        {
            // Going from distances of 6 to 1, find the item in the dictionary
            var next = current.Single(x => x.Value == r); // if this does not return anything then the data is bad

            var found = false;
            var foundIndex = 0;

            // Look in the program for this Key
            for (var i = 0; i < instructions.Count; i++)
            {
                if (instructions[i] == next.Key)
                {
                    found = true;
                    foundIndex = i;
                    break;
                }
            }

            // Update our location, distance, 'path', and prune the item from the program
            if (found)
            {
                current = lookup[next.Key];
                distance += r;
                rearranged.Append($"{instructions[foundIndex]}");
                instructions.RemoveAt(foundIndex);
                break;
            }
        }
    }

    Console.WriteLine($"{program} => {rearranged.ToString()}");
    Console.WriteLine($"\t{distance}");
}

int Measure(string program)
{
    var current = lookup['r'];
    var distance = 0;

    foreach (var c in program)
    {
        distance += current[c];
        current = lookup[c];
    }

    return distance;
}
