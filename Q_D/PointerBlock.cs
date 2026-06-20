using System;
using System.Collections.Generic;
using System.Text;

namespace Q_D
{
    [Serializable()]
    class PointerBlock
    {
        long[] pointerList;
        PointerBlock link;
        int index = 1;
        int size;

        public PointerBlock(int size, long firstPointer)
        {
            this.size = size;
            pointerList = new long[size];
            pointerList[0] = firstPointer;
            link = null;
        }
        //Adding a value into pointer block
        public void Insert(long place)
        {
            if (index < size)
            {
                pointerList[index] = place;
                index++;
            }
            else
            {
                if (link == null)
                {
                    PointerBlock newPointerBlock = new PointerBlock(size, place);
                    link = newPointerBlock;
                }
                else
                {
                    link.Insert(place);
                }
            }
        }
    }
}
