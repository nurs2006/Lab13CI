using Lab13App;

namespace Lab13App.Tests;

[TestFixture]
public class ClassifierTests
{
    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Classify_FirstGreater()
    {
        Assert.That(Classifier.Classify(5, 3), Is.EqualTo("FirstGreater"));
    }

    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Classify_SecondGreater()
    {
        Assert.That(Classifier.Classify(2, 8), Is.EqualTo("SecondGreater"));
    }

    [Test]
    [Category("Regression")]
    public void Classify_Equal()
    {
        Assert.That(Classifier.Classify(4, 4), Is.EqualTo("Equal"));
    }

    [Test]
    [Category("Regression")]
    public void Classify_BothZero()
    {
        Assert.That(Classifier.Classify(0, 0), Is.EqualTo("Zero"));
    }

    [TestCase(-1, 5)]
    [TestCase(5, -1)]
    [TestCase(-3, -3)]
    [Category("Regression")]
    public void Classify_NegativeInput_ReturnsInvalid(int a, int b)
    {
        Assert.That(Classifier.Classify(a, b), Is.EqualTo("Invalid"));
    }

    [TestCase(1, 0, "FirstGreater")]
    [TestCase(0, 1, "SecondGreater")]
    [Category("Regression")]
    public void Classify_BoundaryValues(int a, int b, string expected)
    {
        Assert.That(Classifier.Classify(a, b), Is.EqualTo(expected));
    }
}
