using Common;


// var input  = "[9] [*9] [/2] [1->9] [oct] [bksp]";
var input = "[*9] [0->5] [1->9] [*6] [9] [/2] [6] [oct] [bksp]";

// parse the operations removing brackets and splitting by spaces
var ops = input.Split(' ').Select(s => s.Replace("[", "").Replace("]", "")).ToList();

#region par1
part1();
void part1() {
    // generate all permutations of the operations with lengths 1, 2, and 3
    var combinedOperations = ops.Permutations(1).Concat(ops.Permutations(2)).Concat(ops.Permutations(3));
    
    var uniqueNumbers = new HashSet<int>();
    foreach (var operationSet in combinedOperations) {
        var currentValue = "0";
        foreach (var op in operationSet) {
            currentValue = executeOperations(currentValue, op);
        }

        var number = int.Parse(currentValue);
        if (number != 0) {
            Console.WriteLine($"Operations: {string.Join(", ", operationSet)} => Result: {currentValue}");
            uniqueNumbers.Add(number);
        }
    }

    Console.WriteLine($"Total unique numbers: {uniqueNumbers.Count}");
    Console.WriteLine($"Sum of unique numbers: {uniqueNumbers.Sum()}");
}
#endregion

string executeOperations(string current, string op) {
    if (op == "bksp") {
        return current.Length > 1 ? current[..^1] : "0";
    } else if (op == "oct") {
        return Convert.ToString(int.Parse(current), 8);
    } else if (op.Contains("->")) {
        var parts = op.Split("->");
        return current.Replace(parts[0], parts[1]);
    }

    switch (op[0]) {
        case var digit when char.IsDigit(digit):
            return current != "0" ? current + digit : digit.ToString();
        case '*':
            return (int.Parse(current) * int.Parse(op[1..])).ToString();
        case '/':
            return (int.Parse(current) / int.Parse(op[1..])).ToString();
        default:
            break;

    }

    throw new InvalidOperationException($"Unknown operation: {op}");
}