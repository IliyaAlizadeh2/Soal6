//Soal6
//iliya alizadeh


Console.WriteLine("please enter first number");
int n = Convert.ToInt32(Console.ReadLine()!);

Console.WriteLine("please enter second number");
int m = Convert.ToInt32(Console.ReadLine()!);

if (n > m)
{
    int t = n;
    n = m;
    m = t;
}

Console.WriteLine("\nPrime numbers are:");
for (int i = n; i <= m; i++)
{
    if (IsPrime(i))
        Console.Write($"{i} ");
}

Console.WriteLine("\n\nGoldbach numbers are:");
for (int i = n; i <= m; i++)
{
    if (i > 2 && i % 2 == 0)
    {
        string result = Goldbach(i);
        if (result != "0")
            Console.WriteLine(result);
    }
}

Console.WriteLine("\nLemoin numbers are:");
for (int i = n; i <= m; i++)
{
    if (i > 5 && i % 2 == 1)
    {
        string result = Lemoin(i);
        if (result != "0")
            Console.WriteLine(result);
    }
}

    static bool IsPrime(int inp)
{
    if (inp < 2) return false;
    if (inp == 2) return true;
    if (inp % 2 == 0) return false;

    int i = 3;
    while (i * i <= inp)
    {
        if (inp % i == 0)
            return false;
        i += 2;
    }
    return true;
}

static string Goldbach(int inp)
{
    if (inp <= 2 || inp % 2 != 0)
        return "0";

    for (int p = 2; p <= inp / 2; p++)
    {
        if (IsPrime(p))
        {
            int q = inp - p;
            if (IsPrime(q))
                return $"{inp} = {p} + {q}";
        }
    }
    return "0";
}

static string Lemoin(int inp)
{
    if (inp % 2 == 0 || IsPrime(inp))
        return "0";

    for (int p = 2; p < inp; p++)
    {
        if (!IsPrime(p)) continue;

        for (int m = 2; m < inp; m++)
        {
            if (!IsPrime(m)) continue;

            if (inp == p + (m * m))
                return $"{inp} = {p} + ({m}^2)";
        }
    }
    return "0";
}