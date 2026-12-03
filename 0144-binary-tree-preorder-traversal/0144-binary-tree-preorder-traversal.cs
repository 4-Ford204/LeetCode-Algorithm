/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    List<int> PreOrder { get; set; }

    public IList<int> PreorderTraversal(TreeNode root) {
        PreOrder = new List<int>();
        DFS(root);

        return PreOrder;
    }

    private void DFS(TreeNode node) {
        if (node == null) return;
        
        PreOrder.Add(node.val);
        DFS(node.left);
        DFS(node.right);
    }
}