using System.Diagnostics;
using System.Numerics;
using Common;

#region part1
// part1();
void part1() {
    var tree = loadTree();

    // select nodes with exactly 2 adjacent nodes -> edge
    var edgeNodes = tree.AdjacencyList.Where(kvp => kvp.Value.Count == 2).ToList();
    Debug.Assert(edgeNodes.Count == 4);

    // calculate cost to each edge node for all other nodes
    var costToNodeEdge1 = calculateCostToNode(edgeNodes[0].Key);
    var costToNodeEdge2 = calculateCostToNode(edgeNodes[1].Key);
    var costToNodeEdge3 = calculateCostToNode(edgeNodes[2].Key);
    var costToNodeEdge4 = calculateCostToNode(edgeNodes[3].Key);

    var mid = tree.Nodes
        .Where(node => !edgeNodes.Any(edge => edge.Key == node)) // exclude edge nodes
        .Where(node =>
            // check if the node has equal cost to all edge nodes
            costToNodeEdge1[node] == costToNodeEdge2[node]
            && costToNodeEdge2[node] == costToNodeEdge3[node]
            && costToNodeEdge3[node] == costToNodeEdge4[node]).ToList();

    Console.WriteLine($"Mid node: {mid.First()}");

    Dictionary<int, double> calculateCostToNode(int edge) {
        var costToNode = new Dictionary<int, double>();
        foreach (var node in tree.Nodes) {
            // skip the selected edge node
            if (edge == node) {
                continue;
            }

            if (tree.TryShortestPath(edge, node, _ => 1, out var path, out var totalCost)) {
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
    var gridSize = getGridSize();

    // example
    var target = 7;
    List<(Vector2D path, double totalCost)> nodeCosts = [
        (new(11,20), tree.TryShortestPath(1, target, _ => 1, out var _, out var c1) ? c1 : -1),
        (new(10,22), tree.TryShortestPath(2, target, _ => 1, out var _, out var c2) ? c2 : -1),
        (new(12,20), tree.TryShortestPath(3, target, _ => 1, out var _, out var c3) ? c3 : -1)
    ];

    // var target = 2026;
    // List<(Vector2D path, double totalCost)> nodeCosts = [
    //     (new(47,30), tree.TryShortestPath(1, target, _ => 1, out var _, out var c1) ? c1 : -1),
    //     (new(29,59), tree.TryShortestPath(2, target, _ => 1, out var _, out var c2) ? c2 : -1),
    //     (new(56,35), tree.TryShortestPath(3, target, _ => 1, out var _, out var c3) ? c3 : -1)
    // ];

    var nodeLocation = locate(nodeCosts);
    Debug.Assert(nodeLocation.Count == 1, "Expected exactly one located point");
    Console.WriteLine($"Located points: {string.Join(", ", nodeLocation)}");

    IList<Vector2D> locate(List<(Vector2D path, double totalCost)> refs) {
        int x0 = int.MinValue, x1 = int.MaxValue, y0 = int.MinValue, y1 = int.MaxValue;
        foreach (var (p, d) in refs) {
            x0 = (int)Math.Max(x0, p.X - d); x1 = (int)Math.Min(x1, p.X + d);
            y0 = (int)Math.Max(y0, p.Y - d); y1 = (int)Math.Min(y1, p.Y + d);
        }

        var result = new List<Vector2D>();
        for (var x = x0; x <= x1; x++) {
            for (var y = y0; y <= y1; y++) {
                var ok = true;
                foreach (var (point, distance) in refs) {
                    if (Math.Abs(x - point.X) + Math.Abs(y - point.Y) != distance) {
                        ok = false;
                        break;
                    }
                }

                if (ok) {
                    result.Add(new (x, y));
                }
            }
        }

        return result;
    }

    int getGridSize() {
         // select nodes with exactly 2 adjacent nodes -> edge
        var edgeNodes = tree.AdjacencyList.Where(kvp => kvp.Value.Count == 2).ToList();
        Debug.Assert(edgeNodes.Count == 4);
        
        var firstEdge = edgeNodes.First().Key;
        var farthestEdge = edgeNodes
            .Where(k => k.Key != firstEdge)
            .OrderByDescending(k => tree.TryShortestPath(firstEdge, k.Key, _ => 1, out var _, out var cost) ? cost : -1)
            .Select(k => k.Key)
            .First();
        return farthestEdge / 2;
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