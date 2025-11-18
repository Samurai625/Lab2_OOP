using System;
using System.Linq;
using System.Runtime.ExceptionServices;
namespace ConsoleApp1
{
    public partial class MyMatrix
    {
        private double[,] data;

        public MyMatrix(MyMatrix other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            int h = other.Height;
            int w = other.Width;
            data = new double[h, w];
            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                    data[i, j] = other.data[i, j];
        }

        public MyMatrix(double[,] array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            int h = array.GetLength(0);
            int w = array.GetLength(1);
            data = new double[h, w];
            Array.Copy(array, data, array.Length);
        }

        public MyMatrix(double[][] jagged)
        {
            if (jagged == null)
                throw new ArgumentNullException(nameof(jagged));
            if (jagged.Length == 0)
                throw new ArgumentException("Зубчастний масив не може бути порожнім.", nameof(jagged));

            int h = jagged.Length;
            int w = jagged[0].Length;

            for (int i = 1; i < h; i++)
            {
                if (jagged[i].Length != w)
                    throw new ArgumentException("Зубчастний масив не прямокутний.", nameof(jagged));

            }
            data = new double[h, w];
            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                    data[i, j] = jagged[i][j];
        }

        public MyMatrix(string[] lines)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines));
            if (lines.Length == 0)
                throw new ArgumentException("Масив рядків не може бути порожнім.", nameof(lines));

            int h = lines.Length;
            double[][] temp = new double[h][];

            for (int i = 0; i < h; i++)
            {
                string[] parts = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                    throw new ArgumentException("Рядок не може бути порожнім.", nameof(lines));

                temp[i] = Array.ConvertAll(parts, double.Parse);
            }

            int w = temp[0].Length;
            for (int i = 1; i < h; i++)
            {
                if (temp[i].Length != w)
                    throw new ArgumentException("Різна кількість елементів у рядках.", nameof(lines));
            }

            data = new double[h, w];
            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                    data[i, j] = temp[i][j];
        }
        public MyMatrix(string multiline)
        {
            if (multiline == null)
                throw new ArgumentNullException(nameof(multiline));

            string[] lines = multiline.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            new MyMatrix(lines).CopyTo(ref data);
        }

        private void CopyTo(ref double[,] target)
        {
            target = new double[Height, Width];
            for (int i = 0; i < Height; i++)
                for (int j = 0; j < Width; j++)
                    target[i, j] = data[i, j];
        }

        public int Height => data.GetLength(0);
        public int Width => data.GetLength(1);

        public int getHeight() => Height;
        public int getWidth() => Width;

        public double this[int r, int c]
        {
            get
            {
                if (r < 0 || r >= Height || c < 0 || c >= Width)
                    throw new IndexOutOfRangeException();
                return data[r, c];
            }
            set
            {
                if (r < 0 || r >= Height || c < 0 || c >= Width)
                    throw new IndexOutOfRangeException();
                data[r, c] = value;
            }
        }

        public double GetElement(int r, int c) => this[r, c];
        public void SetElement(int r, int c, double value) => this[r, c] = value;

        public override string ToString()
        {
            string s = "";
            for(int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    s += data[i, j].ToString() + (j + 1 < Width ? "\t" : "");
                }
                if(i + 1 < Height) s += "\n";
            }
            return s;
        }
    }
}