using Lab13App;

namespace Lab13App.Tests;

[TestFixture]
public class StatisticsTests
{
    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Average_PositiveNumbers_ReturnsMean()
    {
        double result = Statistics.Average(new[] { 1, 2, 3, 4 });
        Assert.That(result, Is.EqualTo(2.5));
    }

    [Test]
    [Category("Regression")]
    public void Average_SingleElement_ReturnsElement()
    {
        Assert.That(Statistics.Average(new[] { 7 }), Is.EqualTo(7));
    }

    [Test]
    [Category("Regression")]
    public void Average_NegativeNumbers_ReturnsMean()
    {
        Assert.That(Statistics.Average(new[] { -2, -4, -6 }), Is.EqualTo(-4));
    }

    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Average_EmptyArray_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Statistics.Average(Array.Empty<int>()));
    }

    [Test]
    [Category("Regression")]
    public void Average_Null_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Statistics.Average(null!));
    }

    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Max_ReturnsLargestNumber()
    {
        Assert.That(Statistics.Max(new[] { 3, 9, 1 }), Is.EqualTo(9));
    }

    [Test]
    [Category("Regression")]
    public void Max_AllNegative_ReturnsLargestNumber()
    {
        Assert.That(Statistics.Max(new[] { -5, -1, -8 }), Is.EqualTo(-1));
    }

    [Test]
    [Category("Regression")]
    public void Max_EmptyArray_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Statistics.Max(Array.Empty<int>()));
    }

    [Test]
    [Category("Regression")]
    public void Max_Null_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Statistics.Max(null!));
    }
}
