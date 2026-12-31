namespace JobServiceTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
        }

        [TestMethod]
        public void TestSubString()
        {
            var str = "foo";
            var str2 = "foo";
            var result = str == str2;
            Console.WriteLine($"{str} == {str2} is {result}");
            Assert.IsTrue(result);
        }
    }
}