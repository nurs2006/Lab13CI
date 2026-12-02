namespace Lab13App;

/// <summary>
/// Екі санды салыстыру (№9 зертханалық жұмыстағы Classify әдісі).
/// </summary>
public static class Classifier
{
    public static string Classify(int a, int b)
    {
        if (a < 0 || b < 0)
            return "Invalid";

        if (a == 0 && b == 0)
            return "Zero";

        if (a == b)
            return "Equal";

        return a > b ? "FirstGreater" : "SecondGreater";
    }
}
