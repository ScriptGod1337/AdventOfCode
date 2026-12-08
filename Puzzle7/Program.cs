using System.Diagnostics;
using Common;

#region part1
part1();
void part1() {
    var input = File.ReadAllLines("input.txt")
        .Select(line => line.Replace("is ", string.Empty))
        .Select(line => line.Replace("from ", string.Empty))
        .Select(line => line.Replace("and ", string.Empty))
        .Select(line => line.Split(' '))
        .Select(parts => (key: parts[0], values: parts[1..]))
        .DistinctBy(item => item.key) // just remove multiple path definitions
        .ToDictionary(item => item.key, item => item.values);

    var cache = new Dictionary<string, Vector2D>();
    var start = calculate("SHOVEL");
    Console.WriteLine($"Start: {start}");

    Vector2D calculate(string id) {
        if (cache.TryGetValue(id, out var cached)) {
            return cached;
        }
        Vector2D result;
        var instruction = input[id];

        switch (instruction[0]) {
            case "at": {
                // at X,Y
                var parts = instruction[1].Split(',');
                result = new Vector2D(int.Parse(parts[0]), int.Parse(parts[1]));
                break;
            } case var value when value[0] == '+' || value[0] == '-': {
                // +0,-0 from abcd
                var parts = instruction[0].Split(',');
                var relative = new Vector2D(int.Parse(parts[0]), int.Parse(parts[1]));
                result = calculate(instruction[1]) + relative;
                break;
            } case "between": {
                // between abcd and efgh
                var start = calculate(instruction[1]);
                var end = calculate(instruction[2]);
                result = (start + end) / 2;
                break;
            } default:
                throw new InvalidOperationException($"Unknown instruction: {instruction[0]}");
        }
        Debug.Assert(result != null);
        Console.WriteLine($"Calculated {id}: {result}");

        cache[id] = result;
        return result;
    }
}
#endregion