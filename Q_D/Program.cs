using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Q_D
{
    [Serializable]
    class Program
    {
        static void Main(string[] args)
        {
            string[,] FF = new FormatFile().readIt("C:\\DE\\format_file.txt");
            IndexStructure Idx = new IndexStructure().ReadFromFile("C:\\DE\\index_file.dat");
        }
    }
}
