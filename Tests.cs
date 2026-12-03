namespace Repro;
public class Tests
{
    [Test] public void Passes() => Assert.That(1 + 1, Is.EqualTo(2));
}
