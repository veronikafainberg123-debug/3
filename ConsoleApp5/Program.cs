using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Вариант 1");
        Console.WriteLine("Введите t: ");
        double t1 = Convert.ToDouble(Console.ReadLine());

        double R = 3 * Math.Pow(t1, 2) + 3 * Math.Pow(t1, 5) + 4.9;

        Console.WriteLine($"R = {R}");


        Console.WriteLine("Вариант 2");
        Console.WriteLine("Введите p: ");
        double p1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y1 = Convert.ToDouble(Console.ReadLine());

        double K = Math.Log(Math.Pow(p1, 2) + Math.Pow(y1, 3)) + Math.Exp(p1);

        Console.WriteLine($"K = {K}");


        Console.WriteLine("Вариант 3");
        Console.WriteLine("Введите n: ");
        double n1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y2 = Convert.ToDouble(Console.ReadLine());

        double G = n1 * (y2 + 3.5) + Math.Sqrt(y2);

        Console.WriteLine($"G = {G}");


        Console.WriteLine("Вариант 4");
        Console.WriteLine("Введите a: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите t: ");
        double t = Convert.ToDouble(Console.ReadLine());

        double D = 9.8 * Math.Pow(a, 2) + 5.52 * Math.Cos(Math.Pow(t, 5));

        Console.WriteLine($"D = {D}");


        Console.WriteLine("Вариант 5");
        Console.WriteLine("Введите x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        double L = 1.51 * Math.Cos(Math.Pow(x, 2)) + 2 * Math.Pow(x, 3);

        Console.WriteLine($"L = {L}");


        Console.WriteLine("Вариант 6");
        Console.WriteLine("Введите y: ");
        double y3 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x1 = Convert.ToDouble(Console.ReadLine());

        double M = Math.Cos(2 * y3) + 3.6 * Math.Exp(x1);

        Console.WriteLine($"M = {M}");


        Console.WriteLine("Вариант 7");
        Console.WriteLine("Введите m: ");
        double m = Convert.ToDouble(Console.ReadLine());

        double N = Math.Pow(m, 2) + 2.8 * Math.Abs(m) + 0.55;

        Console.WriteLine($"N = {N}");


        Console.WriteLine("Вариант 8");
        Console.WriteLine("Введите y: ");
        double y4 = Convert.ToDouble(Console.ReadLine());

        double T = Math.Sqrt(Math.Abs(6 * Math.Pow(y4, 2) - 0.1 * y4 + 4));

        Console.WriteLine($"T = {T}");


        Console.WriteLine("Вариант 9");
        Console.WriteLine("Введите y: ");
        double y5 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x2 = Convert.ToDouble(Console.ReadLine());

        double V = Math.Log(y5 + 0.95) + Math.Sin(Math.Pow(x2, 4));

        Console.WriteLine($"V = {V}");


        Console.WriteLine("Вариант 10");
        Console.Write("Введите y: ");
        double y6 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите k: ");
        double k = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x3 = Convert.ToDouble(Console.ReadLine());

        double U = Math.Exp(y6) + 7.355 * Math.Pow(k, 2) + Math.Pow(Math.Sin(x3), 2);

        Console.WriteLine($"U = {U}");


        Console.WriteLine("Вариант 11");
        Console.WriteLine("Введите y: ");
        double y7 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x4 = Convert.ToDouble(Console.ReadLine());

        double S = 9.756 * Math.Pow(y7, 7) + 2 * Math.Tan(x4);

        Console.WriteLine($"S = {S}");


        Console.WriteLine("Вариант 12");
        Console.WriteLine("Введите t: ");
        double t2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x5 = Convert.ToDouble(Console.ReadLine());

        double K1 = 7 * Math.Pow(t2, 2) + 3 * Math.Sin(Math.Pow(x5, 3)) + 9.2;

        Console.WriteLine($"K = {K1}");


        Console.WriteLine("Вариант 13");
        Console.WriteLine("Введите y: ");
        double y8 = Convert.ToDouble(Console.ReadLine());

        double E = Math.Sqrt(Math.Abs(3 * Math.Pow(y8, 2) + 0.5 * y8 + 4));

        Console.WriteLine($"E = {E}");


        Console.WriteLine("Вариант 14");
        Console.WriteLine("Введите y: ");
        double y9 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x6 = Convert.ToDouble(Console.ReadLine());

        double R1 = Math.Abs(Math.Sqrt(Math.Pow(Math.Sin(y9), 2) + 6.835) + Math.Exp(x6));

        Console.WriteLine($"R = {R1}");


        Console.WriteLine("Вариант 15");
        Console.WriteLine("Введите y: ");
        double y10 = Convert.ToDouble(Console.ReadLine());

        double H = Math.Sin(Math.Pow(y10, 2)) - 2.8 * y10 + Math.Sqrt(Math.Abs(y10));

        Console.WriteLine($"H = {H}");


        Console.WriteLine("Вариант 16");
        Console.WriteLine("Введите y: ");
        double y11 = Convert.ToDouble(Console.ReadLine());

        double S1 = Math.Sqrt(Math.Cos(4 * Math.Pow(y11, 2)) + 7.151);

        Console.WriteLine($"S = {S1}");


        Console.WriteLine("Вариант 17");
        Console.WriteLine("Введите y: ");
        double y12 = Convert.ToDouble(Console.ReadLine());

        double N1 = 3 * Math.Pow(y12, 2) + Math.Sqrt(y12 + 1);

        Console.WriteLine($"N = {N1}");


        Console.WriteLine("Вариант 18");
        Console.WriteLine("Введите y: ");
        double y13 = Convert.ToDouble(Console.ReadLine());

        double Z = 3 * Math.Pow(y13, 2) + Math.Sqrt(Math.Pow(y13, 3) + 1);

        Console.WriteLine($"Z = {Z}");


        Console.WriteLine("Вариант 19");
        Console.WriteLine("Введите n: ");
        double n = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y14 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите g: ");
        double g = Convert.ToDouble(Console.ReadLine());

        double P = n * Math.Sqrt(Math.Pow(y14, 3) + 1.09 * g);

        Console.WriteLine($"P = {P}");


        Console.WriteLine("Вариант 20");
        Console.WriteLine("Введите k: ");
        double k1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y15 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x7 = Convert.ToDouble(Console.ReadLine());

        double U1 = Math.Exp(k1 + y15) + Math.Tan(x7) * Math.Sqrt(y15);

        Console.WriteLine($"U = {U1}");


        Console.WriteLine("Вариант 21");
        Console.WriteLine("Введите y: ");
        double y16 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите h: ");
        double h = Convert.ToDouble(Console.ReadLine());

        double P1 = Math.Exp(y16 + 5.5) + 9.1 * Math.Pow(h, 3);

        Console.WriteLine($"P = {P1}");


        Console.WriteLine("Вариант 22");
        Console.WriteLine("Введите u: ");
        double u = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y17 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x8 = Convert.ToDouble(Console.ReadLine());

        double T1 = Math.Sin(2 * u) * Math.Log(2 * Math.Pow(y17, 2) + Math.Sqrt(x8));

        Console.WriteLine($"T = {T1}");


        Console.WriteLine("Вариант 23");
        Console.WriteLine("Введите y: ");
        double y18 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите f: ");
        double f = Convert.ToDouble(Console.ReadLine());

        double G1 = Math.Exp(2 * y18) + Math.Sin(f);

        Console.WriteLine($"G = {G1}");


        Console.WriteLine("Вариант 24");
        Console.WriteLine("Введите y: ");
        double y19 = Convert.ToDouble(Console.ReadLine());

        double F = 2 * Math.Sin(0.214 * Math.Pow(y19, 5) + 1);

        Console.WriteLine($"F = {F}");


        Console.WriteLine("Вариант 25");
        Console.WriteLine("Введите y: ");
        double y20 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите f: ");
        double f1 = Convert.ToDouble(Console.ReadLine());

        double G2 = Math.Exp(2 * y20) + Math.Sin(Math.Pow(f1, 2));

        Console.WriteLine($"G = {G2}");


        Console.WriteLine("Вариант 26");
        Console.WriteLine("Введите p: ");
        double p = Convert.ToDouble(Console.ReadLine());

        double Z1 = Math.Pow(Math.Sin(Math.Pow(p, 2) + 0.4), 3);

        Console.WriteLine($"Z = {Z1}");


        Console.WriteLine("Вариант 27");
        Console.Write("Введите v: ");
        double v = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y21 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x9 = Convert.ToDouble(Console.ReadLine());

        double W = 1.03 * v + Math.Exp(2 * y21) + Math.Tan(Math.Abs(x9));

        Console.WriteLine($"W = {W}");


        Console.WriteLine("Вариант 28");
        Console.WriteLine("Введите y: ");
        double y22 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите h: ");
        double h1 = Convert.ToDouble(Console.ReadLine());

        double T2 = Math.Exp(y22 + h1) + Math.Sqrt(Math.Abs(6.4 * y22));

        Console.WriteLine($"T = {T2}");


        Console.WriteLine("Вариант 29");
        Console.WriteLine("Введите y: ");
        double y23 = Convert.ToDouble(Console.ReadLine());

        double N2 = 3 * Math.Pow(y23, 2) + Math.Sqrt(Math.Abs(y23 + 1));

        Console.WriteLine($"N = {N2}");


        Console.WriteLine("Вариант 30");
        Console.WriteLine("Введите y: ");
        double y24 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите r: ");
        double r = Convert.ToDouble(Console.ReadLine());

        double W1 = Math.Exp(y24 + r) + 7.2 * Math.Sin(r);

        Console.WriteLine($"W = {W1}");
    }
}
