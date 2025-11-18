using System;
using static System.Math;

namespace ConsoleApp1
{
    public class MyFrac
    {
        private long nom;
        private long denom;

        public MyFrac(long nom, long denom)
        {
            if (denom == 0)
                throw new ArgumentException("Знаменник не може бути нулем.");
            this.nom = nom;
            this.denom = denom;
            Normalize();
        }

        public MyFrac(MyFrac other)
        {
            nom = other.nom;
            denom = other.denom;
        }

        public long Nom => nom;
        public long Denom => denom;

        private void Normalize()
        {
            long gcd = GCD(nom, denom);
            nom /= gcd;
            denom /= gcd;

            if (denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }
        }

        private static long GCD(long a, long b)
        {
            while (b != 0)
            {
                (a, b) = (b, a % b);
            }
            return Abs(a);
        }

        public double ToDouble() => (double)nom / denom;

        public string ToStringWithIntPart()
        {
            long intPart = nom / denom;
            long fracNom = Abs(nom % denom);
            if (nom < 0 && fracNom == 0)
                return $"-({intPart})+{fracNom}/{denom})";
            else if (nom < 0 && intPart != 0)
            {
                return $"-({Abs(intPart)}+{fracNom}/{denom})";
            }
            else
            {
                return $"{intPart}+{fracNom}/{denom}";
            }
        }

        public override string ToString() => $"{nom}/{denom}";

        public static MyFrac operator +(MyFrac a, MyFrac b)
            => new MyFrac(a.nom * b.denom + b.nom * a.denom, a.denom * b.denom);

        public static MyFrac operator -(MyFrac a, MyFrac b)
            => new MyFrac(a.nom * b.denom - b.nom * a.denom, a.denom * b.denom);

        public static MyFrac operator *(MyFrac a, MyFrac b)
            => new MyFrac(a.nom * b.nom, a.denom * b.denom);

        public static MyFrac operator /(MyFrac a, MyFrac b)
            => new MyFrac(a.nom * b.denom, a.denom * b.nom);

        public static MyFrac CalcExpr1(int n)
        {
            MyFrac sum = new MyFrac(0, 1);
            for (int k = 1; k <= n; k++)
                sum += new MyFrac(1, k * (k + 1));
            return sum;
        }
        
        public static MyFrac CalcExpr2(int n)
        {
            MyFrac result = new MyFrac(1, 1);
            for (int k = 2; k <= n; k++)
                result *= new MyFrac(1,1) - new MyFrac(1, k * k); 
            return result;
        }
    }
}

