using System;
namespace ConsoleApp1
{
    public partial class MyMatrix
    {
        public static MyMatrix operator +(MyMatrix a, MyMatrix b)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (b == null) throw new ArgumentNullException(nameof(b));

            if (a.Height != b.Height || a.Width != b.Width)
                throw new InvalidOperationException("Матриці повинні мати однакові розміри для додавання.");

            int h = a.Height;
            int w = a.Width;
            double[,] result = new double[h, w];
            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                    result[i, j] = a[i, j] + b[i, j];

            return new MyMatrix(result);
        }

        public static MyMatrix operator *(MyMatrix a, MyMatrix b)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (b == null) throw new ArgumentNullException(nameof(b));

            if (a.Width != b.Height)
                throw new InvalidOperationException("Кількість стовпців матриці A повинна дорівнювати кількості рядків матриці B для множення.");

            int h = a.Height;
            int w = b.Width;
            int inner = a.Width;
            double[,] result = new double[h, w];

            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < inner; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            return new MyMatrix(result);
        }

        private double[,] GetTransponedArray()
        {
            int h = Height;
            int w = Width;
            double[,] transponed = new double[w, h];
            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                    transponed[j, i] = data[i, j];
            return transponed;
        }

        public MyMatrix GetTransponedCopy()
        {
            double[,] transponed = GetTransponedArray();
            return new MyMatrix(transponed);
        }
        
        public void TransponeMe()
        {
            data = GetTransponedArray();
        }
    }
}