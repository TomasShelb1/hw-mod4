namespace hw_mod4
{
    //1
    struct Vector3D
    {
        public double X;
        public double Y;
        public double Z;
        public Vector3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector3D Multiply(double scalar)
        {
            return new Vector3D(X * scalar, Y * scalar, Z * scalar);
        }

        public Vector3D Add(Vector3D other)
        {
            return new Vector3D(X + other.X, Y + other.Y, Z + other.Z);
        }

        public Vector3D Subtract(Vector3D other)
        {
            return new Vector3D(X - other.X, Y - other.Y, Z - other.Z);
        }

        public void Display(string message)
        {
            Console.WriteLine($"{message}: ({X}, {Y}, {Z})");
        }
    }

    //2
    struct DecimalNum
    {
        private int value;
        public DecimalNum(int number)
        {
            value = number;
        }

        private string ConvertToBase(int targetBase)
        {
            if (value == 0) return "0";
            string result = "";
            int temp = value;
            string digits = "0123456789ABCDEF";

            while (temp > 0)
            {
                int remainder = temp % targetBase;
                result = digits[remainder] + result;
                temp /= targetBase;
            }
            return result;
        }

        public string ToBinary() => ConvertToBase(2);
        public string ToOctal() => ConvertToBase(8);
        public string ToHexadecimal() => ConvertToBase(16);

        public void DisplayAll()
        {
            Console.WriteLine($"Decimal: {value}");
            Console.WriteLine($"Binary: {ToBinary()}");
            Console.WriteLine($"Octal: {ToOctal()}");
            Console.WriteLine($"Hexadecimal: {ToHexadecimal()}");
        }
    }

    //3
    struct RGBColor
    {
        public byte R;
        public byte G;
        public byte B;
        public RGBColor(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }
        public string ToHex()
        {
            return $"#{R:X2}{G:X2}{B:X2}";
        }

        public string ToCmyk()
        {
            double rf = R / 255.0;
            double gf = G / 255.0;
            double bf = B / 255.0;

            double k = 1 - Math.Max(rf, Math.Max(gf, bf));
            if (k == 1) return "C: 0%, M: 0%, Y: 0%, K: 100%";

            double c = (1 - rf - k) / (1 - k);
            double m = (1 - gf - k) / (1 - k);
            double y = (1 - bf - k) / (1 - k);
            return $"C: {Math.Round(c * 100)}%, M: {Math.Round(m * 100)}%, Y: {Math.Round(y * 100)}%, K: {Math.Round(k * 100)}%";
        }

        public string ToHsl()
        {
            double rf = R / 255.0;
            double gf = G / 255.0;
            double bf = B / 255.0;

            double max = Math.Max(rf, Math.Max(gf, bf));
            double min = Math.Min(rf, Math.Min(gf, bf));
            double delta = max - min;

            double h = 0, s = 0, l = (max + min) / 2;

            if (delta != 0)
            {
                s = l > 0.5 ? delta / (2 - max - min) : delta / (max + min);

                if (max == rf) h = (gf - bf) / delta + (gf < bf ? 6 : 0);
                else if (max == gf) h = (bf - rf) / delta + 2;
                else h = (rf - gf) / delta + 4;

                h *= 60;
            }
            return $"H: {Math.Round(h)}°, S: {Math.Round(s * 100)}%, L: {Math.Round(l * 100)}%";
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Vector3D v1 = new Vector3D(1, 2, 3);
            Vector3D v2 = new Vector3D(4, 5, 6);

            Vector3D sum = v1.Add(v2);
            Vector3D diff = v1.Subtract(v2);
            Vector3D scaled = v1.Multiply(10);

            Console.WriteLine("--- Vector operations results ---");
            v1.Display("Vector 1");
            v2.Display("Vector 2");
            Console.WriteLine("---------------------------------");
            sum.Display("Sum (v1 + v2)");
            diff.Display("Difference (v1 - v2)");
            scaled.Display("Scaled v1 (v1 * 10)");

            //2
            DecimalNum myNum = new DecimalNum(255);

            Console.WriteLine("\n--- Number system conversion ---");
            myNum.DisplayAll();
            Console.WriteLine("---------------------------------");
            DecimalNum anotherNum = new DecimalNum(42);
            anotherNum.DisplayAll();

            //3
            RGBColor tomato = new RGBColor(255, 99, 71);

            Console.WriteLine("\n--- Color conversion results ---");
            Console.WriteLine($"RGB: ({tomato.R}, {tomato.G}, {tomato.B})");
            Console.WriteLine($"HEX: {tomato.ToHex()}");
            Console.WriteLine($"CMYK: {tomato.ToCmyk()}");
            Console.WriteLine($"HSL: {tomato.ToHsl()}");

        }
    }
}
