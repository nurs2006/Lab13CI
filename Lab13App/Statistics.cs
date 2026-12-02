namespace Lab13App;

/// <summary>
/// Сандар жиымының статистикасы (№7 зертханалық жұмыстағы Average әдісі).
/// </summary>
public static class Statistics
{
    public static double Average(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            throw new ArgumentException("Жиым бос болмауы керек.", nameof(numbers));

        long sum = 0;
        foreach (int n in numbers)
            sum += n;

        return (double)sum / numbers.Length;
    }

    public static int Max(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            throw new ArgumentException("Жиым бос болмауы керек.", nameof(numbers));

        int max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
            if (numbers[i] > max)
                max = numbers[i];

        return max;
    }
}
