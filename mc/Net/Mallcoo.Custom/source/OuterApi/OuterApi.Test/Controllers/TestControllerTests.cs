using Microsoft.VisualStudio.TestTools.UnitTesting;
using OuterApi.Controllers;
using OuterApi.Test.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OuterApi.Controllers.Tests
{
    [TestClass()]
    public class TestControllerTests
    {
        [TestMethod()]
        public void InvokeTest()
        {
            var res = OuterApiClient.Get("Test/Invoke");
            Assert.AreEqual(res, "OK");
        }
    }
}