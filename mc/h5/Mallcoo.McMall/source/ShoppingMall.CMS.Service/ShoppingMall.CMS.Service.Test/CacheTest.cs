using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingMall.Web.Util.Cache;
using System.Threading;

namespace ShoppingMall.CMS.Service.Test
{
    [TestClass]
    public class CacheTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            int timeout = 5;
            string key = "key123";
            var cache = System.Runtime.Caching.MemoryCache.Default;
            var elements = cache.Get(key) as string;
            if (string.IsNullOrWhiteSpace(elements))
            {
                cache.AddOrGetExistingWithTimeout(key, "value", timeout);
            }
            Thread.Sleep((timeout - 1) * 1000);
            var obj = cache.Get(key);
            Assert.IsNotNull(obj);
            Thread.Sleep(1000);
            obj = cache.Get(key);
            Assert.IsNull(obj);
        }
    }
}
