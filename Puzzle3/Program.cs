using Common;

var matrix = Matrix<bool>.LoadFile("input.txt", c => c == '#');
part1();
part2();

#region part2
void part2() {
    var result = new HashSet<Square>();
    for (var row = 0; row < matrix.RowCount; row++) {
        var squaresInRow = countSquaresInRow(row);
        result.UnionWith(squaresInRow);
    }
    // Console.WriteLine($"Squares (part2): {string.Join("\n", result)}");
    Console.WriteLine($"Total count (part2): {result.Count}");

    #region helper functions
    ISet<Square> countSquaresInRow(int row) {
        var result = new HashSet<Square>();
        for (var col = 0; col < matrix.ColumnCount; col++) {
            if (isTree(new Vector2D(row, col))) {
                result.UnionWith(countSquaresForElement(row, col));
            }
        }

        return result;
    }

    ISet<Square> countSquaresForElement(int row, int col) {
        var result = new HashSet<Square>();

        // search in some rectangle defined by the current element and the elements to its bottom-right
        for (var nextRow = row; nextRow < matrix.RowCount; nextRow++) {
            for (var nextCol = col; nextCol < matrix.ColumnCount; nextCol++) {
                // skip the current element itself
                if (new Vector2D(col, row) == new Vector2D(nextCol, nextRow)) {
                    continue;
                }

                var square = isSquare(new Vector2D(row, col), new Vector2D(nextRow, nextCol));
                if (square != null) {
                    result.Add(square);
                }
            }
        }

        return result;
    }

    Square? isSquare(Vector2D pos, Vector2D next) {
        if (!isTree(pos) || !isTree(next)) {
            return null;
        }

        // get direction
        var direction = pos - next;
        direction = new Vector2D(direction.Y, -direction.X); // rotate 90 degrees clockwise

        // calulate other two edges of the square based on the direction
        var edge1 = pos + direction;
        var edge2 = next + direction;
        var isSquare = isTree(edge1) && isTree(edge2);
        if (isSquare) {
            return new Square(pos, next, edge1, edge2);
        } else {
            return null;
        }
    }
    #endregion
}
#endregion part2

#region part1
void part1() {
    long totalCount = 0;
    for (var row = 0; row < matrix.RowCount; row++) {
        totalCount += countSquaresInRow(row);
    }
    Console.WriteLine($"Total count (part1): {totalCount}");

    #region helper functions
    long countSquaresInRow(int row) {
        long count = 0;
        for (var col = 0; col < matrix.ColumnCount; col++) {
            if (isTree(new Vector2D(row, col))) {
                count += countSquaresForElement(row, col);
            }
        }
        return count;
    }

    long countSquaresForElement(int row, int col) {
        long count = 0;

        for (var nextCol = col + 1; nextCol < matrix.ColumnCount; nextCol++) {
            if (!isTree(new Vector2D(row, nextCol))) {
                continue;
            }

            var len = nextCol - col;
            if (isTree(new Vector2D(row + len, col)) && isTree(new Vector2D(row + len, nextCol))) {
                count++;
            }
        }
        return count;
    }
    #endregion
}
#endregion

bool isTree(Vector2D pos) {
    if (matrix.IsOutOfArea(pos)) {
        return false;
    } else {
        return matrix[pos.X, pos.Y];
    }
}

sealed class Square : IEquatable<Square> {
    private readonly HashSet<Vector2D> corners;

    public Square(Vector2D c1, Vector2D c2, Vector2D c3, Vector2D c4) {
        corners = new HashSet<Vector2D> { c1, c2, c3, c4 };
        if (corners.Count != 4) {
            throw new ArgumentException("A square needs 4 distinct corners.");
        }
    }

    public bool Equals(Square? other) =>
        other is not null && corners.SetEquals(other.corners);

    public override bool Equals(object? obj) => Equals(obj as Square);

    // order-independent: summing is commutative, so corner order doesn't matter
    public override int GetHashCode() =>
        corners.Aggregate(0, (h, c) => unchecked(h + c.GetHashCode()));

    public override string ToString() => $"Square: {string.Join(", ", corners)}";
}