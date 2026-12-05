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
// Console.WriteLine($"yo {minSteps("yo")}");
#endregion

# region partt
part1();
void part1() {
    long sum = 0;
    foreach (var line in File.ReadLines("input.txt")) {
        var steps = minSteps(line);
        Console.WriteLine($"Line: {line}, Steps: {steps}");
        sum += steps;
    }
    Console.WriteLine(sum);
}
#endregion

# region part2
part2();
void part2() {
    var full = string.Join(string.Empty, File.ReadLines("input.txt"));
    Console.WriteLine($"Full: {full}, Steps: {minSteps(full)}");
}       
#endregion

int minSteps(string input) {
    for (var n = 1; n < input.Length; n++) {
        if (validatePattern(input, n)) {
            return n;
        }
    }

    // no pattern found, return length of input
    return input.Length;
}

bool validatePattern(string input, int length) {
    var pattern = input[..length].ToCharArray();
    for (var n = length; n < input.Length; n++) {
        var c = input[n];
        if (c == '?') {
            continue; // can be any colour, so skip this one
        }
        
        var slot = n % length;
        if (pattern[slot] == '?') {
            pattern[slot] = c;   // first known colour fixes this slot
        } else if (pattern[slot] != c) {
            return false; // mismatch, so pattern is invalid
        }
    }

    return true; // all slots match, so pattern is valid
}

enum Colors {
    r = 0,
    o = 1,
    y = 2,
    g = 3,
    b = 4,
    v = 5,
};