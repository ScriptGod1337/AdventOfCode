using System.Text;

// string pattern = "abcde";
// var start = 60;
// var len = 10;

string pattern = "njdpgsrw";
var start = 1342;
var len = 16;

# region part1
part1();

void part1() {
    var sb = new StringBuilder(pattern);
    int n = 0;
    while (sb.Length < start + len) {
        sb.Append(new string([.. sb.ToString().Substring(n, n + 1).Reverse()]));
        Console.WriteLine($"Step{n + 1}: {sb}");
        n++;
    }
    Console.WriteLine($"Result: {sb.ToString().Substring(start - 1, len)}");
}
# endregion