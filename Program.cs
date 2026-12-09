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

// ClassTask 3
{
    int Reverse(int n)
    {
        int rev = 0;
        for (int i = n; i > 0; i /= 10)
        {
            int digit = i % 10;
            rev = rev * 10 + digit;
        }
        return rev;
    }

    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine(Reverse(n));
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

// ClassTask 5 - Section 1
{
    void PrintSpaces(int number)
    {
        for (int i = 0; i < number; i++)
        {
            Console.Write(" ");
        }
    }

    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    int n = int.Parse(Console.ReadLine()!);
    PrintSpaces(n);
    PrintStars(n);
}

// ClassTask 5 - Section 2
{
    void PrintSpaces(int number)
    {
        for (int i = 0; i < number; i++)
        {
            Console.Write(" ");
        }
    }

    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    void PrintRightTriangle(int size)
    {
        for (int i = 1; i <= size; i++)
        {
            PrintSpaces(size - i);
            PrintStars(i);
        }
    }

    int size = int.Parse(Console.ReadLine()!);
    PrintRightTriangle(size);
}

// ClassTask 5 - Section 3
{
    void PrintSpaces(int number)
    {
        for (int i = 0; i < number; i++)
        {
            Console.Write(" ");
        }
    }

    void PrintStars(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    void Tree(int height)
    {
        for (int row = 1; row <= height; row++)
        {
            PrintSpaces(height - row);
            PrintStars(row * 2 - 1);
        }

        for (int trunk = 0; trunk < 2; trunk++)
        {
            PrintSpaces(height - 2);
            PrintStars(3);
        }
    }

    int height = int.Parse(Console.ReadLine()!);
    Tree(height);
}

// HomeTask 1
{
    int EvenCount(int n)
    {
        int cnt = 0;
        for (int i = n; i > 0; i /= 10)
        {
            int digit = i % 10;
            if (digit % 2 == 0)
            {
                cnt++;
            }
        }
        return cnt;
    }

    int OddCount(int n)
    {
        int cnt = 0;
        for (int i = n; i > 0; i /= 10)
        {
            int digit = i % 10;
            if (digit % 2 != 0)
            {
                cnt++;
            }
        }
        return cnt;
    }

    int DigitCount(int n)
    {
        int cnt = 0;
        for (int i = n; i > 0; i /= 10)
        {
            cnt++;
        }
        return cnt;
    }

    int SumDigit(int n)
    {
        int sum = 0;
        for (int i = n; i > 0; i /= 10)
        {
            int digit = i % 10;
            sum += digit;
        }
        return sum;
    }

    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Even:{EvenCount(n)}");
    Console.WriteLine($"Odd:{OddCount(n)}");
    Console.WriteLine($"Digit:{DigitCount(n)}");
    Console.WriteLine($"Sum:{SumDigit(n)}");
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

// HomeTask 3
{
    int MinDigit(int n)
    {
        int min = 9;
        for (int i = n; i > 0; i /= 10)
        {
            int digit = i % 10;
            if (digit < min)
            {
                min = digit;
            }
        }
        return min;
    }

    int MaxDigit(int n)
    {
        int max = 0;
        for (int i = n; i > 0; i /= 10)
        {
            int digit = i % 10;
            if (digit > max)
            {
                max = digit;
            }
        }
        return max;
    }

    int n = int.Parse(Console.ReadLine()!);
    int minD = MinDigit(n);
    int maxD = MaxDigit(n);
    Console.WriteLine($"{minD} + {maxD} = {minD + maxD}");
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

// HomeTask 6
{
    int Divisors(int x)
    {
        int cnt = 0;
        for (int i = 1; i <= x; i++)
        {
            if (x % i == 0)
            {
                Console.Write(i + " ");
                cnt++;
            }
        }
        Console.WriteLine();
        return cnt;
    }

    int x = int.Parse(Console.ReadLine()!);
    Divisors(x);
}

// HomeTask 7
{
    void IncrementArrayElements(ref int[] arr, ref int val)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] += val;
        }
    }

    int n = int.Parse(Console.ReadLine()!);
    int[] arr = new int[n];
    for (int i = 0; i < n; i++)
    {
        arr[i] = int.Parse(Console.ReadLine()!);
    }
    int val = int.Parse(Console.ReadLine()!);
    IncrementArrayElements(ref arr, ref val);
    Console.Write("[");
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write(arr[i]);
        if (i < arr.Length - 1)
        {
            Console.Write(", ");
        }
    }
    Console.WriteLine("]");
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
