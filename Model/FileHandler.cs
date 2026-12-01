using System;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.IO;
using System.Text;

namespace VEKTO.Model {
    internal static class FileHandler 
    {
        public static List<string> Read(string filePath) 
        {

            List<string> lines = [];

            using (StreamReader sr = new StreamReader(filePath)) 
            {
                string line;
                while ((line = sr.ReadLine()) != null) 
                {
                    lines.Add(line);
                }
            }

            return lines;
        }

        public static void Write(string filePath, List<string> lines) 
        {
            using (StreamWriter sw = new StreamWriter(filePath)) 
            {

                foreach (string line in lines) 
                {
                    sw.WriteLine(line);
                }
            }
        }
    }
}
