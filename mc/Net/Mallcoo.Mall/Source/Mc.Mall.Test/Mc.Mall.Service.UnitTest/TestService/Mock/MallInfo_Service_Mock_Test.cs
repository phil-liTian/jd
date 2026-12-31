using Mc.Mall.Repository.Fakes;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.Fakes;
using Mc.Mall.Service.UnitTest.Utils.Repository;
using Microsoft.QualityTools.Testing.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Mall.Service.UnitTest.Service.Mock
{
    /// <summary>
    /// 商场测试-Mock
    /// </summary>
    [TestClass]
    public class MallInfo_Service_Mock_Test
    {
        /// <summary>
        /// 商场-查询
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Get_MallInfo_Basic_Test()
        {
            var result = new GetMallInfoResponse();

            var getMallInfoRequest = new GetMallInfoRequest
            {
                MallID = 10008
            };

            //ShimsContext
            using (ShimsContext.Create())
            {
                #region Arrange

                //Mall Repository->GetMall
                Func<Mc.Mall.Entity.Mall> GetMall = () =>
                {
                    var mall = new Mc.Mall.Entity.Mall
                    {
                        ID = 10008,
                        Name = "猫酷测试商场",
                    };

                    return mall;
                };
                MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.Mall, long>.GetByExpressionAsync(GetMall);

                //MallConfig Repository->GetMallConfig
                Func<Mc.Mall.Entity.MallConfig> GetMallConfig = () =>
                {

                    var mallConfig = new Mc.Mall.Entity.MallConfig
                    {
                        ID = 10008,
                        Remark = "猫酷测试商场",
                    };

                    return mallConfig;
                };
                MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.MallConfig, long>.GetByExpressionAsync(GetMallConfig);

                //Region Repository->GetRegion
                Func<Mc.Mall.Entity.Region> GetRegion = () =>
                {
                    var region = new Mc.Mall.Entity.Region
                    {
                        ID = 1000010,
                        Name = "上海"
                    };

                    return region;
                };
                MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.Region, long>.GetByExpressionAsync(GetRegion);
                #endregion

                #region Act

                result = await MallInfoService.GetMallInfo(getMallInfoRequest);

                #endregion
            }

            #region Assert

            Assert.AreEqual(10008, result.Data.MallID);
            Assert.AreEqual("上海", result.Data.Province);

            #endregion
        }


        /// <summary>
        /// 商场-更新
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Update_MallInfo_Basic_Test()
        {
            ResponseModel result = new ResponseModel();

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

            //ShimsContext
            using (ShimsContext.Create())
            {
                //构造Mock
                ShimResponseModel.Constructor = (model) =>
                {
                    model.Code = -1;
                    model.Message = "失败";
                };

                //属性Mock
                ShimResponseModel.AllInstances.CodeGet = (model) =>
                {
                    return -3;
                };
                ShimResponseModel.AllInstances.MessageGet = (model) =>
                {
                    return "异常";
                };

                //方法Mock
                ShimMallRepo.AllInstances.UpdateFloorListInt64ListOfFloor = async (mallRepo,mallID, floorList) =>
                  await Task.Run(() =>
                  {
                      //无返回值
                  });
                
                //Act
                result = await MallInfoService.UpdateMallInfo(updateMallInfoRequest);

                //隔离范围Assert
                //Assert.AreEqual(-2, result.Code);
                //Assert.AreEqual("异常", result.Message);
            }

            //Assert
            Assert.AreEqual(-1, result.Code);
        }


    }
}
