using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
namespace Q_D
{
    [Serializable()]
    class IndexStructure
    {
        BinaryTreeNode Root;
        bool isAdded = false;
        int PointerBlockSize;
        public void Add(int val, long place)
        {
            Add_Cycle(Root, val, place);
            isAdded = false;

        }
        public PointerBlock Find(int val)
        {
            //Find and return the related pointer block 
            return new PointerBlock(34, 234);
        }
        public IndexStructure(int firstValue, int PointerBlockSize)
        {
            this.PointerBlockSize = PointerBlockSize;
            Root = new BinaryTreeNode(firstValue, new PointerBlock(PointerBlockSize, firstValue));
        }
        public IndexStructure()
        {

        }

        private void Add_Cycle(BinaryTreeNode currentRoot, int val, long place)
        {
            if (currentRoot == null)
                return;

            bool isRight = true;

            if (currentRoot.value > val)
            {
                Add_Cycle(currentRoot.left, val, place);
                isRight = false;
            }

            else if (currentRoot.value < val)
                Add_Cycle(currentRoot.right, val, place);

            else
            {
                currentRoot.block.Insert(place);
                isAdded = true;
            }
            if (isAdded == false)
            {
                BinaryTreeNode newNode = new BinaryTreeNode(val, new PointerBlock(PointerBlockSize, place));
                if (isRight == true)
                    currentRoot.right = newNode;
                else
                    currentRoot.left = newNode;
                isAdded = true;
            }

        }

        public void WriteIntoFile(string file)
        {
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(new FileStream(file, FileMode.OpenOrCreate), this);
        }

        public IndexStructure ReadFromFile(string file)
        {
            BinaryFormatter bf = new BinaryFormatter();
            return (IndexStructure)bf.Deserialize(new FileStream(file, FileMode.Open));
        }
    }
}
