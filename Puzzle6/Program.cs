using System.Diagnostics;
using Common;

#region part1
part1();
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