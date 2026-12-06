using Common;


// var input  = "[9] [*9] [/2] [1->9] [oct] [bksp]";
var input = "[*9] [0->5] [1->9] [*6] [9] [/2] [6] [oct] [bksp]";

// parse the operations removing brackets and splitting by spaces
var ops = input.Split(' ').Select(s => s.Replace("[", "").Replace("]", "")).ToList();

#region par1
// part1();
void part1() {
    // generate all permutations of the operations with lengths 1, 2, and 3
    var combinedOperations = ops.Permutations(1).Concat(ops.Permutations(2)).Concat(ops.Permutations(3));
    
    var uniqueNumbers = new HashSet<int>();
    foreach (var operationSet in combinedOperations) {
        var currentValue = 0;
        foreach (var op in operationSet) {
            currentValue = executeOperations(currentValue, op);
        }

        if (currentValue != 0) {
            Console.WriteLine($"Operations: {string.Join(", ", operationSet)} => Result: {currentValue}");
            uniqueNumbers.Add(currentValue);
        }
    }

    Console.WriteLine($"Total unique numbers: {uniqueNumbers.Count}");
    Console.WriteLine($"Sum of unique numbers: {uniqueNumbers.Sum()}");
}
#endregion

#region part2
part2();
void part2() {
    var visited = new HashSet<(int, string)>();
    var uniqueNumbers = new HashSet<int>();

    ops.ForEach(op => dfs(0, op));

    void dfs(int currentValue, string op) {
        // if we've already visited this state, return
        if (visited.Contains((currentValue, op))) {
            return;
        }
        visited.Add((currentValue, op));

        // execute the operation and get the new value
        var newValue = executeOperations(currentValue, op);
        if (newValue <= 9999) {
            uniqueNumbers.Add(newValue);
            ops.ForEach(nextOp => dfs(newValue, nextOp));
        }
        // else, no new value is generated, so we don't continue this path
    }

    Console.WriteLine($"Total unique numbers: {uniqueNumbers.Count}");
    Console.WriteLine($"Sum of unique numbers: {uniqueNumbers.Sum()}");
}
#endregion

static int executeOperations(int current, string op) {
    if (op == "bksp") {
        return current > 0 ? current / 10 : 0;
    } else if (op == "oct") {
        return int.Parse(Convert.ToString(current, 8));
    } else if (op.Contains("->")) {
        var parts = op.Split("->");
        return int.Parse(current.ToString().Replace(parts[0], parts[1]));
    }

    switch (op[0]) {
        case var digit when char.IsDigit(digit):
            return current * 10 + int.Parse(op);
        case '*':
            return current * int.Parse(op[1..]);
        case '/':
            return current / int.Parse(op[1..]);
        default:
            break;

    }

    throw new InvalidOperationException($"Unknown operation: {op}");
}