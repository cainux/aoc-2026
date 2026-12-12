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
    };

}

string Rearrange(string program)
{
    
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
