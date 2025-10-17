namespace dz_metod;

class Program
{
    static void Main(string[] args)
    {
        int[,,] x = new int[1, 1, 3] { { { 5, 4, 6 } } };
        Faktorial(x);
        int[] n = new int[] { 7, 12, 5, 8 };
        MinElement(n);
        OneSimvol("ertenkele");
        SadeVeMurekkeb(7);
        Polindrom(1, 122);
        MaxTekrarlanan("salam");
        Ucbucag(3, 4, 5);
        OrtaSimvol("market");
        SumSade(247);
        MaxEded(269);
        Sira(1378);
        SameNumber(1121);
    }
    public static void Faktorial(int[,,] x)
    {
        foreach (int n in x)
        {
            int fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            Console.WriteLine($"{n}={fact}");
        }
    }
    public static void MinElement(int[] x)
    {
        int min = 0;
        for (int i = 1; i < x.Length; i++)
        {
            if (x[i] < x[min])
                min = i;
        }
        int[] newX = new int[x.Length - 1];
        int index = 0;
        for (int i = 0; i < x.Length; i++)
        {
            if (i != min)
            {
                newX[index] = x[i];
                index++;
            }
        }
        foreach (int num in newX)
        {
            Console.WriteLine(num + " ");
        }
    }
    public static void OneSimvol(string x)
    {
        char result = ' ';
        for (int i = 0; i < x.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < x.Length; j++)
            {
                if (x[i] == x[j])
                    count++;
            }
            if (count == 1)
            {
                result = x[i];
                break;
            }
        }
        Console.WriteLine(result);
    }
    public static void SadeVeMurekkeb(int x)
    {
        if (x < 2)
            Console.WriteLine("ni prostoe, ni sostovnoe");
        else
        {
            for (int i = 2; i < x; i++)
            {
                if (x % i == 0)
                {
                    Console.WriteLine("sostovnoe");
                    break;
                }
                else
                {
                    Console.WriteLine("prostoe");
                    break;
                }

            }
        }
    }
    public static void Polindrom(int n, int m)
    {
        for (int i = n; i <= m; i++)
        {
            int par = 0;
            int temp = i;
            while (temp > 0)
            {
                int r = temp % 10;
                par = par * 10 + r;
                temp /= 10;
            }
            if (i == par)
                Console.WriteLine(i);
        }
    }
    public static void MaxTekrarlanan(string x)
    {
        int max = 0;
        char result = ' ';
        for (int i = 0; i < x.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < x.Length; j++)
            {
                if (x[i] == x[j])
                    count++;

            }
            if (count > max)
            {
                max = count;
                result = x[i];
            }
        }
        Console.WriteLine(result);
        Console.WriteLine(max);
    }
    public static void Ucbucag(int a, int b, int c)
    {
        if ((a * a) + (b * b) == (c * c))
            Console.WriteLine("eto pryamouqolniy treuqolnik");
        else
            Console.WriteLine("eto ne pryamouqolniy treuqolnik");
    }
    public static void OrtaSimvol(string x)
    {
        int m = x.Length;
        if (m % 2 == 1)
            Console.WriteLine(x[m / 2]);
        else
            Console.WriteLine(x[m / 2 - 1].ToString() + x[m / 2].ToString());
    }
    public static void SumSade(int x)
    {
        int sum = 0;
        while (x > 0)
        {
            int d = x % 10;
            if (d == 2 || d == 3 || d == 5 || d == 7)
                sum += d;
            x /= 10;
        }
        Console.WriteLine(sum);
    }
    public static void MaxEded(int x)
    {
        int[] d = new int[3];
        int i = 0;
        while (x > 0)
        {
            d[i] = x % 10;
            x /= 10;
            i++;
        }
        Array.Sort(d);
        Array.Reverse(d);
        int result = d[0] * 100 + d[1] * 10 + d[2];
        Console.WriteLine(result);
    }
    public static void Sira(int x)
    {
        bool t = true;
        int l = 10;
        while (x > 0)
        {
            int d = x % 10;
            x /= 10;
            if (d >= l)
            {
                t = false;
                break;
            }
            l = d;
        }
        if (t)
            Console.WriteLine("po vozrastaniyu");
        else
            Console.WriteLine("po ubivaniyu");
    }
    public static void SameNumber(int x)
    {
        bool t = true;
        int l = x % 10;
        while (x > 0)
        {
            int d = x % 10;
            x /= 10;
            if (d != l)
            {
                t = false;
                break;
            }
        }
        if (t)
            Console.WriteLine("same");
        else
            Console.WriteLine("differetn");

    }
}

