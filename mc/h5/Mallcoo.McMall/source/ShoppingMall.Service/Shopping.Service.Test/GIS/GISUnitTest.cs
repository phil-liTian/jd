using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raven.Rpc.HttpProtocol;
using ShoppingMall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Service.Test.GIS
{

    [TestClass]
    public class GISUnitTest
    {
        public GISUnitTest()
        {
            string url = "http://shopping.service-t.mallcoo.cn/";
            //string url = "http://localhost:8280/"; 
            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(url, timeout: 1000 * 90));
        }
        [TestMethod]
        public async Task GetLocat() {
         var response = await ShoppingMall.Service.Client.APIClient.GetInstance.GetGISLocat(new ShoppingMall.ContractModel.GIS.GetLocatRequest { 
            Lat= "39.984154",
            Ing= "116.307490",
            });

            Assert.IsFalse(response.Code != (int)CodeEnum.Success, response.Message.ToString());
        }
    }
}
