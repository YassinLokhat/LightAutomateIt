using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LightAutoMateItLibrary
{
    public class PixelColorManager
    {
        public string FilePath { get; private set; }
        public Dictionary<string, Point> Points { get; private set; }
        public Dictionary<string, int> Colors { get; private set; }
        public Dictionary<string, PixelColor> PixelColors { get; private set; }

        public PixelColorManager(string filePath = "PixelColor.csv")
        {
            FilePath = filePath;

            if (!File.Exists(filePath))
            {
                TextWriter csvFileWriter = new StreamWriter(File.Open(filePath, FileMode.Create), new UTF8Encoding(true));
                csvFileWriter.WriteLine("Name,X,Y,Color,Comments");
                csvFileWriter.Close();
            }

            TextReader textReader = new StreamReader(File.Open(filePath, FileMode.Open), new UTF8Encoding(true));
            Points = new Dictionary<string, Point>();
            Colors = new Dictionary<string, int>();
            PixelColors = new Dictionary<string, PixelColor>();
            string line = textReader.ReadLine();
            List<string> info = line.Split(',').ToList();
            if (info.Count == 1)
                info = line.Split('\t').ToList();
            int nameIndex = info.IndexOf("Name");
            int xIndex = info.IndexOf("X");
            int yIndex = info.IndexOf("Y");
            int colorIndex = info.IndexOf("Color");

            line = textReader.ReadLine();
            while (!String.IsNullOrEmpty(line))
            {
                info = line.Split(',').ToList();

                if (info[xIndex].Length * info[yIndex].Length != 0)
                    Points[info[nameIndex]] = new Point(int.Parse(info[xIndex]), int.Parse(info[yIndex]));
                if (!String.IsNullOrEmpty(info[colorIndex]))
                    Colors[info[nameIndex]] = int.Parse(info[colorIndex].Replace("0x", ""), System.Globalization.NumberStyles.HexNumber);

                if (Points.ContainsKey(info[nameIndex]) && Colors.ContainsKey(info[nameIndex]))
                    PixelColors[info[nameIndex]] = new PixelColor(Colors[info[nameIndex]], Points[info[nameIndex]]);

                line = textReader.ReadLine();
            }
            textReader.Close();
        }
    }
}
