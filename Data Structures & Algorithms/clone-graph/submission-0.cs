/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution {
    public Node CloneGraph(Node node) {
        if (node is null) {
            return null;
        }

        Node root = new(node.val);

        Dictionary<Node, Node> dict = [];
        dict[node] = root;

        Queue<Node> queue = [];
        queue.Enqueue(node);

        while (queue.TryDequeue(out Node current)) {
            foreach (var n in current.neighbors) {
                if (!dict.ContainsKey(n)) {
                    dict[n] = new(n.val);
                    queue.Enqueue(n);
                }

                dict[current].neighbors.Add(dict[n]);
            }
        }

        return root;
    }
}
