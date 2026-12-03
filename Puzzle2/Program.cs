Console.WriteLine("Hello, World!");

// Console.WriteLine($"{Distance(Waypoints.r, Waypoints.o)}");
// Console.WriteLine($"{Distance(Waypoints.r, Waypoints.r)}");
// Console.WriteLine($"{Distance(Waypoints.o, Waypoints.b)}");
// Console.WriteLine($"{Distance(Waypoints.b, Waypoints.g)}");

int Distance(Waypoints a, Waypoints b) {
    return (b - a + Enum.GetNames<Waypoints>().Length - 1) % Enum.GetNames<Waypoints>().Length + 1;
    // if (a == b) {
    //     return Enum.GetNames(typeof(Waypoints)).Length;
    // } else if ((int)a < (int)b) {
    //     return Math.Abs((int)a - (int)b);
    // } else if ((int)a > (int)b) {
    //     return Enum.GetNames<Waypoints>().Length - Math.Abs((int)a - (int)b);
    // } else {
    //     throw new ArgumentException("Invalid waypoints comparison");
    // }
}

var content = string.Join(string.Empty, File.ReadLines("input.txt"));
var waypoints = content.Select(c => Enum.Parse<Waypoints>(c.ToString())).ToList();

int calculateWay(List<Waypoints> waypoints) {
    var current = Waypoints.r;
    var distance = 0;
    foreach (var w in waypoints) {
        var next = w;
        Console.WriteLine($"Current: {current}, Next: {next}, Distance: {Distance(current, next)}");
        distance += Distance(current, next);
        current = next;
    }

    return distance;
}

#region part1
int distance = calculateWay(waypoints);
Console.WriteLine($"Total distance: {distance}");
#endregion

#region part2
var rearrangeDistance = calculateReArrange(waypoints);
Console.WriteLine($"Rearrange distance: {rearrangeDistance}");

// group and count
int calculateReArrange(List<Waypoints> waypoints) {
    var newWaypoints = new List<Waypoints>();
    var current = Waypoints.r;
    while (waypoints.Count > 0) { 
        var nextMax = waypoints.Distinct().OrderByDescending(w => Distance(current, w)).First();
        newWaypoints.AddRange(waypoints.FindAll(w => w == nextMax));
        waypoints.RemoveAll(w => w == nextMax);
        current = nextMax;
    }

    return calculateWay(newWaypoints);
}
#endregion

enum Waypoints {
    r = 1,
    o = 2,
    y = 3,
    g = 4,
    b = 5,
    v = 6,
};