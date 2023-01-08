using System;
using System.Text.RegularExpressions;


namespace FrogGraphicEngine
{
    public class Avatar
    {
        public int[][] animation = { };
        public int code = 0;
        public string filename = "";
        public string type = "";
        public int number = 0;

        public Avatar(string filename)
        {
            this.filename = filename;
            this.type = Regex.Replace(filename, @"[\d-]", string.Empty);
            this.number = Int32.Parse(Regex.Match(filename, @"\d+").Value);
            this.code = getCode(this.type, this.number);
        }

        public static int getCode(string type, int number)
        {
            switch (type)
            {
                case "mh":
                    return 98304 + number;
                case "mb":
                    return 32768 + number;
                case "mg":
                    return 163840 + number;
                case "fh":
                    return 65536 + number;
                case "fb":
                    return 0 + number;
                case "fg":
                    return 131072 + number;
                case "mf":
                    return 229376 + number;
                default:
                    return number;
            }
        }
    }
}
