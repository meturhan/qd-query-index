using System;
using System.Collections.Generic;
using System.Text;

namespace Q_D
{
    [Serializable()]
    class BinaryTreeNode
    {
        public int value;
        public BinaryTreeNode left;
        public BinaryTreeNode right;
        public PointerBlock block;

        public BinaryTreeNode(int value_T, PointerBlock block_T)
        {
            value = value_T;
            block = block_T;
            left = null;
            right = null;
        }
    }
}
