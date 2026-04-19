using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_24
{
    internal class Lab24_3
    {
        public static string Run()
        {
            StringBuilder sb = new StringBuilder();
            string path = "text.txt";

            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("Hello");
                sw.WriteLine(123);
                sw.WriteLine(3.14);
            }

            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine("Append line");
            }

            using (StreamReader sr = new StreamReader(path))
            {
                char[] buffer = new char[5];
                sr.Read(buffer, 0, 5);
                sb.AppendLine("5 chars: " + new string(buffer));
            }

            using (StreamReader sr = new StreamReader(path))
            {
                sb.AppendLine("All text:");
                sb.AppendLine(sr.ReadToEnd());
            }

            using (StreamReader sr = new StreamReader(path))
            {
                sb.AppendLine("Lines:");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    sb.AppendLine(line);
                }
            }

            using (StreamReader sr = new StreamReader(path))
            {
                sb.AppendLine("Char by char:");
                while (!sr.EndOfStream)
                {
                    sb.Append((char)sr.Read());
                }
            }

            return sb.ToString();
        }
    }
}
