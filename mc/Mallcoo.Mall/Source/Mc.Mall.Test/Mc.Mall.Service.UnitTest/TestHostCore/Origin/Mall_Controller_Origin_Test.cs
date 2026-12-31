using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Controllers;

namespace Mc.Mall.Service.UnitTest.HostCore.Origin
{
    [TestClass]
    public class Mall_Controller_Origin_Test
    {
        MallController mallController = new MallController();

        [TestMethod]
        public async Task Get_MallInfo_Basic_Test()
        {
            var result = new GetMallInfoResponse();

            var getMallInfoRequest = new GetMallInfoRequest
            {
                MallID = 10008
            };

            result = await mallController.GetMallInfo(getMallInfoRequest);

            Assert.AreEqual(10008, result.Data.MallID);
        }
    }



}
