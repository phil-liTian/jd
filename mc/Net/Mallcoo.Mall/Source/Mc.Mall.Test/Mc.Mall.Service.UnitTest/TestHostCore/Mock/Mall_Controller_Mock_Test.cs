using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Controllers;
using Microsoft.QualityTools.Testing.Fakes;
using Mc.Mall.Service.Fakes;

namespace Mc.Mall.Service.UnitTest.HostCore.Mock
{
    [TestClass]
    public class Mall_Controller_Mock_Test
    {
        MallController mallController = new MallController();

        [TestMethod]
        public async Task Get_MallInfo_Basic_Test()
        {
            var result = new GetMallInfoResponse();
            long requestMallID = 0;

            var getMallInfoRequest = new GetMallInfoRequest{
                MallID=10008
            };

            //ShimsContext
            using (ShimsContext.Create())
            {
                ShimMallInfoService.GetMallInfoGetMallInfoRequest = async (request) =>

                await Task.Run<GetMallInfoResponse>(()=>
                {
                    requestMallID = request.MallID;

                    var response = new GetMallInfoResponse
                    {
                        Code = 1,
                        Message = "Success",
                        Data = new MallInfoModel
                        {
                            MallID = 10008,
                            MallName = "猫酷测试商场"
                        }
                    };

                    return response;
                });

                result = await mallController.GetMallInfo(getMallInfoRequest);
            }

            Assert.AreEqual(10008, requestMallID);
            Assert.AreEqual(10008, result.Data.MallID);
        }
    }



}
