using System.Diagnostics;
using Common;

#region part1
part1();
void part1() {
    var tree = loadTree();

    // select nodes with exactly 2 adjacent nodes -> edge
    var cornerNodes = tree.AdjacencyList
        .Where(kvp => kvp.Value.Count == 2)
        .Select(kvp => kvp.Key)
        .ToList();
    Debug.Assert(cornerNodes.Count == 4);

    // calculate cost to each edge node for all other nodes
    var costToNodeCorner1 = calculateCostToNode(cornerNodes[0]);
    var costToNodeCorner2 = calculateCostToNode(cornerNodes[1]);
    var costToNodeCorner3 = calculateCostToNode(cornerNodes[2]);
    var costToNodeCorner4 = calculateCostToNode(cornerNodes[3]);

    var mid = tree.Nodes
        .Where(node => !cornerNodes.Any(edge => edge == node)) // exclude edge nodes
        .Where(node =>
            // check if the node has equal cost to all edge nodes
            costToNodeCorner1[node] == costToNodeCorner2[node]
            && costToNodeCorner2[node] == costToNodeCorner3[node]
            && costToNodeCorner3[node] == costToNodeCorner4[node]).ToList();

    Console.WriteLine($"Mid node: {mid.First()}");

    Dictionary<int, double> calculateCostToNode(int corner) {
        var costToNode = new Dictionary<int, double>();
        foreach (var node in tree.Nodes) {
            // skip the selected edge node
            if (corner == node) {
                continue;
            }

            if (tree.TryShortestPath(corner, node, _ => 1, out var path, out var totalCost)) {
                costToNode[node] = totalCost;
            }
        }

        return costToNode;
    }
}
#endregion

#region  part2
part2();
void part2() {
    var tree = loadTree();

    // Coordinates handed to us by the puzzle, and the node we have to place.
    var knownNodes = new Dictionary<int, Vector2D> {
        [1] = new(47, 30),
        [2] = new(29, 59),
        [3] = new(56, 35),
    };
    var targetNode = 2026;

     // select nodes with exactly 2 adjacent nodes -> corners of the rectangle
    var cornerNodes = tree.AdjacencyList.Where(kvp => kvp.Value.Count == 2).ToList();
    Debug.Assert(cornerNodes.Count == 4);
    
    // get distances to other corners
    var firstCorner = cornerNodes.First();
    var cornerDistances = cornerNodes
        .Where(k => k.Key != firstCorner.Key)
        .Select(k => (k.Key, Cost: tree.TryShortestPath(firstCorner.Key, k.Key, _ => 1, out var _, out var cost) ? cost : -1))
        .OrderByDescending(k => k.Cost)
        .ToList();
    var size = (long)cornerDistances[0].Cost / 2;

    // build axis
    var axis1Corners = new List<int> { firstCorner.Key, cornerDistances[0].Key };
    var axis2Corners = new List<int> { cornerDistances[1].Key, cornerDistances[2].Key};
    var gridCornerPos = new List<Vector2D> {
        new(0, 0),
        new(size, size),
        new(size, 0),
        new(0, size),
    };

    // try all combinations of axis and coordinates
    for (var n = 0; n < 2; n++) { 
        // flip the axis to get the other diagonal
        var coners1 = (n == 0) ? axis1Corners : axis2Corners;
        var coners2 = (n == 0) ? axis2Corners : axis1Corners;

        // combine the two axes in all possible ways, and check if the known nodes match the coordinates
        foreach (var diagonalFlip in Enumerable.Range(0, 2).Permutations(2)) {
            var corners = new[] {
                coners1[diagonalFlip[0]],
                coners1[(diagonalFlip[0] + 1) % 2],
                coners2[diagonalFlip[1]],
                coners2[(diagonalFlip[1] + 1) % 2]
            };

            // locate the target node based on the known nodes and their coordinates
            var grid = new Dictionary<int, Vector2D>() {
                { corners[0], gridCornerPos[0] },
                { corners[1], gridCornerPos[1] },
                { corners[2], gridCornerPos[2] },
                { corners[3], gridCornerPos[3] }
            };

            // check if all know nodes positions have the same distance
            var distance = findCommonDistance(grid);
            if (distance == null) {
                continue;
            }

            Console.WriteLine(locateNode(grid, targetNode) + distance);
        }
    }

    Vector2D locateNode(Dictionary<int, Vector2D> grid, int node) {
        // Any corner serves as origin
        var origin = grid.First();
        var alongX = grid.First(c => c.Key != origin.Key && c.Value.Y == origin.Value.Y);
        var alongY = grid.First(c => c.Key != origin.Key && c.Value.X == origin.Value.X);

        var spanX = Math.Abs(alongX.Value.X - origin.Value.X);
        var spanY = Math.Abs(alongY.Value.Y - origin.Value.Y);

        var fromOrigin = calculateDistance(origin.Key, node);
        var offsetY = (fromOrigin + calculateDistance(alongX.Key, node) - spanX) / 2;
        var offsetX = (fromOrigin + calculateDistance(alongY.Key, node) - spanY) / 2;

        // step from the origin corner towards the inside of the square
        return new Vector2D(
            origin.Value.X + Math.Sign(alongX.Value.X - origin.Value.X) * offsetX,
            origin.Value.Y + Math.Sign(alongY.Value.Y - origin.Value.Y) * offsetY);
    }

    long calculateDistance(int from, int to) {
        if (!tree.TryShortestPath(from, to, _ => 1, out var _, out var totalCost)) {
            throw new InvalidOperationException($"no path from {from} to {to}");
        }

        return (long)totalCost;
    }

    Vector2D? findCommonDistance(Dictionary<int, Vector2D> grid) {
        // locate known nodes in the grid
        Vector2D? distance = null;
        foreach (var (k, v) in knownNodes) {
            var foundPos = locateNode(grid, k);
            var currentDistance = v - foundPos;
            if (distance == null) {
                distance = currentDistance;
            } else if (distance != currentDistance) {
                distance = null; // different distance
                break;
            }
        }

        return distance;
    }
}
#endregion

Tree<int, int> loadTree() {
    var tree = new Tree<int, int>();
    
    foreach(var line in File.ReadLines("input.txt")) {
        var lineParts = line.Split('-');
        var from = int.Parse(lineParts[0]);
    
        var tos = lineParts[1].Split(",");
        foreach (var toStr in tos) {
            var to = int.Parse(toStr);
            tree.AddEdge(to, from, 1);
            tree.AddEdge(from, to, 1);
        }
    }

    return tree;
}