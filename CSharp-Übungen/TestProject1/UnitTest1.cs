namespace TestProject1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void Test1()
        {
            int erste = -3;
            int zweite = 14;

            double ergebnis = erste / zweite;
            double gerundetesErgebnis = Math.Round(ergebnis, 2);

            Assert.That(gerundetesErgebnis, Is.EqualTo(-0.21));
        }
    }
}



















/*
 *      bool[] bools = { false, false, true };
        string example = string.Empty;
        int number = 2;

        Assert.Pass(); //Marks the test as passed.

        Assert.Fail(); //Marks the test as failed.

        Assert.Warn("The Login has failed. Try again."); //Issues a warning using the message provided.

        Assert.IsFalse(false); //Assert that a condition is false.

        Assert.IsTrue(true); //Asserts that a condition is true.

        Assert.Contains(true, bools); //Asserts that an object is contained in a collection.

        Assert.IsNotNull(example); //Verifies that the object that is passed in is not equal to null.

        Assert.That(example, Is.Empty); //Apply a constraint to an actual value.

        Assert.Multiple(() => //Warps code containing a series of assertions, which should all be executed, even if they failed.
        {
            Assert.That(example, Is.Empty);
            Assert.Contains(true, bools);
            Assert.That(number, Is.EqualTo(2));           
 *      });
 */
