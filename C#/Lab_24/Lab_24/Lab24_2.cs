using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_24
{
    internal class Lab24_2
    {
        public static string Run()
        {
            StringBuilder sb = new StringBuilder();
            string path = "data.bin";

            using (BinaryWriter bw = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                bw.Write(10);
                bw.Write(2.5);
                bw.Write(true);
                bw.Write("Hello".ToCharArray());
            }

            using (BinaryWriter bw = new BinaryWriter(File.Open(path, FileMode.Append)))
            {
                bw.Write(999);
            }

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                fs.Seek(0, SeekOrigin.Begin);
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(111);
                }
            }

            using (BinaryReader br = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                sb.AppendLine(br.ReadInt32().ToString());
                sb.AppendLine(br.ReadDouble().ToString());
                sb.AppendLine(br.ReadBoolean().ToString());
                sb.AppendLine(new string(br.ReadChars(5)));
                sb.AppendLine(br.ReadInt32().ToString());
            }

            return sb.ToString();
        }
    }
}
