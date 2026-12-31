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
    /// 商场测试-Origin
    /// </summary>
    [TestClass]
    public class MallInfo_Service_Origin_Test
    {
        [TestMethod]
        public async Task Get_MallInfo_Basic_Test()
        {
            var result = new GetMallInfoResponse();

            var getMallInfoRequest = new GetMallInfoRequest
            {
                MallID = 10008
            };

            result = await MallInfoService.GetMallInfo(getMallInfoRequest);

            Assert.AreEqual(10008, result.Data.MallID);
        }


        [TestMethod]
        public async Task Update_MallInfo_Basic_Test()
        {
            var result = new ResponseModel();

            var updateMallInfoRequest = new UpdateMallInfoRequest
            {
                UpdateItem = Mc.Mall.Service.ContractModel.MallUpdateItem.NONE,
                MallInfo = new MallInfoModel
                {
                    MallID = 10008,
                    MallName = "猫酷测试商场",
                    FloorList = new List<Mc.Mall.Service.ContractModel.Floor>() {
                        new Mc.Mall.Service.ContractModel.Floor{ ID=0,Name="F1"},
                        new Mc.Mall.Service.ContractModel.Floor{ ID=1,Name="F2"}
                    }
                }
            };

            result = await MallInfoService.UpdateMallInfo(updateMallInfoRequest);

            Assert.AreEqual(1, result.Code);
        }



    }
}

