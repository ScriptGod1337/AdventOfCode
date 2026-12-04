using Common;
using System.Text;

#region test
// Console.WriteLine($"rrr {minSteps("rrr")}");
// Console.WriteLine($"rgbrgbrgbr {minSteps("rgbrgbrgbr")}");
// Console.WriteLine($"ovyvoovy {minSteps("ovyvoovy")}");
// Console.WriteLine($"bvbgbvbg {minSteps("bvbgbvbg")}");
// Console.WriteLine($"bbbbbbbb {minSteps("bbbbbbbb")}");
// Console.WriteLine($"?rv {minSteps("?rv")}");
// Console.WriteLine($"o??v???y {minSteps("o??v???y")}");
// Console.WriteLine($"??bg?v?? {minSteps("??bg?v??")}");
// Console.WriteLine($"??b?????  {minSteps("??b?????")}");
Console.WriteLine($"yo {minSteps("yo")}");
#endregion

long sum = 0;
foreach (var line in File.ReadLines("input.txt")) {
    var steps = minSteps(line);
    Console.WriteLine($"Line: {line}, Steps: {steps}");
    sum += steps;
}
Console.WriteLine(sum);

int minSteps(string input) {
    // all wildcards
    if (!input.Any(c => c != '?')) {
        return 1;
    }
    
    // find all wildcard positions
    var wildcardIndex = input.Select((c, i) => (c, i)).Where(x => x.c == '?').Select(x => x.i).ToList();
    if (wildcardIndex.Count == 0) {
        return minStepsNoWildcards(input); // no wildcards, just compute directly
    }
    
    // compute all combinations of colors for the wildcard positions
    var min = int.MaxValue;
    foreach (var combination in Enum.GetValues<Colors>().Permutations(wildcardIndex.Count)) {
        var copy = new StringBuilder(input);
        for (var i = 0; i < wildcardIndex.Count; i++) {
            copy[wildcardIndex[i]] = combination[i].ToString()[0];
        }

        var oldMin = min;
        min = Math.Min(min, minStepsNoWildcards(copy.ToString()));
        if (min != oldMin) {
            Console.WriteLine($"New min found: {min} for combination {string.Join("", combination)} => {copy}");
        }
    }

    return min;
}

int minStepsNoWildcards(string input) {
    var min = int.MaxValue;
    string? foundPattern = null;
    for (var i = 1; i < input.Length; i++) {
        var part = input[..i];
        var copy = string.Concat(Enumerable.Repeat(part, (int)Math.Floor((double)input.Length / part.Length)));
        if (input.StartsWith(copy)) {
            min = Math.Min(min, part.Length);
            foundPattern = part;
        }
    }

    // if no repeating pattern is found, the minimum steps is the length of the input
    if (min == int.MaxValue) {
        return input.Length;
    } else {
        return min;
    } 
}

enum Colors {
    r = 0,
    o = 1,
    y = 2,
    g = 3,
    b = 4,
    v = 5,
};