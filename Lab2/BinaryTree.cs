using System;

namespace Lab32_Variant7
{
    public class TreeNode<T> where T : class
    {
        public T Data { get; set; }
        public TreeNode<T>? Left { get; set; }
        public TreeNode<T>? Right { get; set; }

        public TreeNode(T data)
        {
            Data = data;
        }
    }

    public class BinaryTree<T> where T : class, IComparable<T>
    {
        public TreeNode<T>? Root { get; private set; }

        public void Add(T item)
        {
            if (item == null) return;
            Root = InsertRec(Root, item);
        }

        private TreeNode<T> InsertRec(TreeNode<T>? node, T item)
        {
            if (node == null)
                return new TreeNode<T>(item);

            if (item.CompareTo(node.Data) < 0)
                node.Left = InsertRec(node.Left, item);
            else
                node.Right = InsertRec(node.Right, item);

            return node;
        }

        public void TraversePreorder(Action<T> visit)
        {
            PreorderRec(Root, visit);
        }

        private void PreorderRec(TreeNode<T>? node, Action<T> visit)
        {
            if (node == null) return;
            visit(node.Data);
            PreorderRec(node.Left, visit);
            PreorderRec(node.Right, visit);
        }
    }
}