namespace Common;

public static class PermutationExtensions {
    /// <summary>Lazily yields all permutations (optionally of length k) of the source.</summary>
    public static IEnumerable<T[]> Permutations<T>(this IEnumerable<T> source, int k) {
        var items = source as IReadOnlyList<T> ?? source.ToArray();
        if (k < 0) {
            throw new ArgumentOutOfRangeException(nameof(k));
        }
        return Iterate();

        IEnumerable<T[]> Iterate() {
            int n = items.Count;
            if (n == 0 && k > 0) {
                yield break;
            }
            var idx = new int[k];                       // odometer: one digit per position, base n
            while (true) {
                var r = new T[k];
                for (int i = 0; i < k; i++) {
                    r[i] = items[idx[i]];
                }
                yield return r;

                int pos = k - 1;                        // increment odometer with carry
                while (pos >= 0 && ++idx[pos] == n) {
                    idx[pos--] = 0; 
                }
                if (pos < 0) {
                    yield break;
                }
            }
        }
    }
}