// ClassTask 1
{
    void PrintFromNumberToOne(int number)
    {
        for (int i = number; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();
    }

    int n = int.Parse(Console.ReadLine()!);
    PrintFromNumberToOne(n);
}

// ClassTask 2
{
    int Sum(int a, int b, int c, int d)
    {
        return a + b + c + d;
    }

    int a = int.Parse(Console.ReadLine()!);
    int b = int.Parse(Console.ReadLine()!);
    int c = int.Parse(Console.ReadLine()!);
    int d = int.Parse(Console.ReadLine()!);
    Console.WriteLine(Sum(a, b, c, d));
}

// ClassTask 4 - Section 1
{
    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    int n = int.Parse(Console.ReadLine()!);
    PrintStars(n);
}

// ClassTask 4 - Section 2
{
    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    void PrintSquare(int size)
    {
        for (int i = 0; i < size; i++)
        {
            PrintStars(size);
        }
    }

    int size = int.Parse(Console.ReadLine()!);
    PrintSquare(size);
}

// ClassTask 4 - Section 3
{
    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    void PrintRectangle(int width, int height)
    {
        for (int i = 0; i < height; i++)
        {
            PrintStars(width);
        }
    }

    int width = int.Parse(Console.ReadLine()!);
    int height = int.Parse(Console.ReadLine()!);
    PrintRectangle(width, height);
}

// ClassTask 4 - Section 4
{
    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    void PrintTriangle(int size)
    {
        for (int i = 1; i <= size; i++)
        {
            PrintStars(i);
        }
    }

    int size = int.Parse(Console.ReadLine()!);
    PrintTriangle(size);
}

// HomeTask 2
{
    int Add(int a, int b)
    {
        return a + b;
    }

    int Subtract(int a, int b)
    {
        return a - b;
    }

    int Multiply(int a, int b)
    {
        return a * b;
    }

    int Division(int a, int b)
    {
        return a / b;
    }

    int a = int.Parse(Console.ReadLine()!);
    int b = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Add:{Add(a, b)}");
    Console.WriteLine($"Subtract:{Subtract(a, b)}");
    Console.WriteLine($"Multiply:{Multiply(a, b)}");
    Console.WriteLine($"Division:{Division(a, b)}");
}

// HomeTask 4
{
    int Pow(int x, int y)
    {
        int pow = 1;
        for (int i = 0; i < y; i++)
        {
            pow *= x;
        }
        return pow;
    }

    int x = int.Parse(Console.ReadLine()!);
    int y = int.Parse(Console.ReadLine()!);
    Console.WriteLine(Pow(x, y));
}

// HomeTask 5
{
    void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    int x = int.Parse(Console.ReadLine()!);
    int y = int.Parse(Console.ReadLine()!);
    Swap(ref x, ref y);
    Console.WriteLine($"x = {x}");
    Console.WriteLine($"y = {y}");
}

// HomeTask 8
{
    int MinNumber(int a, int b, int c, int d)
    {
        int min = a;
        if (b < min) min = b;
        if (c < min) min = c;
        if (d < min) min = d;
        return min;
    }

    int a = int.Parse(Console.ReadLine()!);
    int b = int.Parse(Console.ReadLine()!);
    int c = int.Parse(Console.ReadLine()!);
    int d = int.Parse(Console.ReadLine()!);
    Console.WriteLine(MinNumber(a, b, c, d));
}

// HomeTask 9
{
    int Min(int val1, int val2)
    {
        if (val1 < val2)
        {
            return val1;
        }
        return val2;
    }

    int a = int.Parse(Console.ReadLine()!);
    int b = int.Parse(Console.ReadLine()!);
    Console.WriteLine(Min(a, b));
}

// HomeTask 10
{
    int Max(int val1, int val2)
    {
        if (val1 > val2)
        {
            return val1;
        }
        return val2;
    }

    int a = int.Parse(Console.ReadLine()!);
    int b = int.Parse(Console.ReadLine()!);
    Console.WriteLine(Max(a, b));
}