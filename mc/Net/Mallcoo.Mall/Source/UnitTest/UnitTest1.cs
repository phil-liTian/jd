using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var x = Mc.Mall.Cache.IndexPageCache.Instance.Get(10008, Mc.Mall.Enum.PlatForm.Ali);
            Console.WriteLine("cache ",(x!=null? "ok":"no"));
        }
    }
}
