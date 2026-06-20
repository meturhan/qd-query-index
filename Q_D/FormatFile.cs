using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Q_D
{
    //Format file'ýn okunduðu classtýr.
    class FormatFile
    {
        public string[,] readIt(string formatFile)
        {
            int boyut = new StreamReader(formatFile).ReadToEnd().Split('\n').Length;
            string[] FF_TEMP;            
            string[,] FF = new string[boyut,5];
            int i = 0;                        
            StreamReader Sr = File.OpenText(formatFile);
            while(Sr.EndOfStream == false)
            {
                FF_TEMP = Sr.ReadLine().Split(',');
                for (int j = 0; j < FF_TEMP.Length; j++)
                    FF[i, j] = FF_TEMP[j];
                i++;
            }
            return FF;
        }

    }
}
