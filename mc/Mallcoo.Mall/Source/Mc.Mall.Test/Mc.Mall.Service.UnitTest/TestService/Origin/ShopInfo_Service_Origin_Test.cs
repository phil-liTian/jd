using Mc.Mall.Service.ContractModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.UnitTest.Service.Origin
{
    /// <summary>
    /// 商家测试-Origin
    /// </summary>
    [TestClass]
    public class ShopInfo_Service_Origin_Test
    {
        [TestMethod]
        public async Task Get_ShopInfo_Basic_Test()
        {
            var result = new GetShopInfoResponse();

            var getShopInfoRequest = new GetShopInfoRequest
            {
                MallID=10008,
                ShopID = 1004514
            };

            result = await ShopInfoService.GetShopInfo(getShopInfoRequest);

            Assert.AreEqual(1004514, result.Data.ShopID);
        }


        [TestMethod]
        public async Task Update_ShopInfo_Basic_Test()
        {
            var result = new ResponseModel();

            var updateShopInfoRequest = new UpdateShopInfoRequest
            {
                MallID=10008,
                ShopID= 1004514,
                ShopFloorList = new List<Mc.Mall.Service.ContractModel.ShopFloor>() {
                        new Mc.Mall.Service.ContractModel.ShopFloor{ FloorID=0,FloorName="F1"},
                        new Mc.Mall.Service.ContractModel.ShopFloor{ FloorID=1,FloorName="F2"}
                    }

            };

            result = await ShopInfoService.UpdateShopInfo(updateShopInfoRequest);

            Assert.AreEqual(1, result.Code);
        }



    }
}
