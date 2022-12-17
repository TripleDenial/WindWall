using System.Data;

namespace WWCoreLib.DataStructures {
    public class AvlTreeNode {
        private readonly AvlTreeIndexInfo index;
        private AvlTreeNode left;
        private AvlTreeNode right;
        
        public int Index => index.Index;
        public ulong Data => index.Data;
        public int Height { get; set; }

        public AvlTreeNode Right {
            get { return right; }
            set { index.Right = value == null ? -1 : value.Index; right = value; }
        }
        public AvlTreeNode Left {
            get { return left; }
            set { index.Left = value == null ? -1 : value.Index; left = value; }
        }


        public AvlTreeNode(AvlTreeIndexInfo index) {
            this.index = index;
            Height = 1;
        }
        
        static public AvlTreeNode Insert(AvlTreeNode node, AvlTreeIndexInfo index) {
            if (node == null) return new AvlTreeNode(index);
            if (index == null) return node;

            if (index.Data < node.Data) {
                node.Left = Insert(node.Left, index);
            } else {
                node.Right = Insert(node.Right, index);
            }

            return node.Balance();
        }

        public AvlTreeNode Balance() {
            AdjustHeight();
            if (index.HeightDifference == 2) {
                if (right.index.HeightDifference < 0) right = RotateRight(right);
                return RotateLeft(this);
            }
            if (index.HeightDifference == -2) {
                if (left.index.HeightDifference > 0) left = RotateLeft(left);
                return RotateRight(this);
            }
            return this;
        }

        public void AdjustHeight() {
            index.HeightDifference = (sbyte)((right?.Height ?? 0) - (left?.Height ?? 0));
            Height = 1 + (index.HeightDifference < 0 ? left?.Height ?? 0 : right?.Height ?? 0);
        }

        static public AvlTreeNode RotateRight(AvlTreeNode node) {
            if (node == null) return node;

            AvlTreeNode leftNode = node.Left;
            node.Left = leftNode.Right;
            leftNode.Right = node;

            node.AdjustHeight();
            leftNode.AdjustHeight();

            return leftNode;
        }
        static public AvlTreeNode RotateLeft(AvlTreeNode node) {
            if (node == null) return node;

            AvlTreeNode rightNode = node.right;
            node.Right = rightNode.Left;
            rightNode.Left = node;

            node.AdjustHeight();
            rightNode.AdjustHeight();

            return rightNode;
        }        
    }
}
