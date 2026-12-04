Console.WriteLine("Hello, World!");

var numberCount = new Dictionary<string, long>();
foreach (var line in File.ReadLines("input.txt")) {
    long count;
    if (numberCount.TryGetValue(line, out var currentCount)) {
       count = currentCount + 1;
    } else {
        count = 1;
    }

    numberCount[line] = count;
}

part1();
part2();

void part1() {
    long sum = 1;
    foreach (var kvp in numberCount.OrderByDescending(kvp => kvp.Value).Take(3)) {
        sum *= long.Parse(kvp.Key);
    }

    Console.WriteLine($"Most {sum}");
}

void part2() {
    long sum = 1;
    foreach (var kvp in numberCount.OrderBy(kvp => kvp.Value).Take(3)) {
        sum *= long.Parse(kvp.Key);
    }

    Console.WriteLine($"Least {sum}");
}

enum Waypoints {
    r = 0,
    o = 1,
    y = 2,
    g = 3,
    b = 4,
    v = 5,
};