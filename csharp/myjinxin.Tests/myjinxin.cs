namespace myjinxin.Tests;

public class myjinxin
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void BasicTests()
    {
        var kata = new Kata();

        Assert.That(kata.ArrayPacking(new int[] { 24, 85, 0 }), Is.EqualTo(21784), "For a = [24, 85, 0]");

        Assert.That(kata.ArrayPacking(new int[] { 23, 45, 39 }), Is.EqualTo(2567447), "For a = [23, 45, 39]");

    }
}
