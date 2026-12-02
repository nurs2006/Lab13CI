using Lab13App;

namespace Lab13App.Tests;

/// <summary>
/// CI тапқан регрессияны қайталайтын тесттер.
/// Қате: Average әдісінде (double) түрлендіруі алынып тасталып,
/// бүтін санды бөлу орындалды, нәтиженің бөлшек бөлігі жоғалды.
/// </summary>
[TestFixture]
public class AverageRegressionTests
{
    [TestCase(new[] { 1, 2 }, 1.5)]
    [TestCase(new[] { 1, 1, 2 }, 4.0 / 3)]
    [TestCase(new[] { -1, -2 }, -1.5)]
    [Category("Regression")]
    public void Average_FractionalMean_IsNotTruncated(int[] numbers, double expected)
    {
        Assert.That(Statistics.Average(numbers), Is.EqualTo(expected).Within(1e-9));
    }
}
