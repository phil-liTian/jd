using Mc.Mall.Entity;
using Mc.Mall.Repository.Fakes;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.UnitTest.Utils.Repository;
using Microsoft.QualityTools.Testing.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.Service.UnitTest.Initialize;
using Mc.Mall.Service.UnitTest.Common.ApiClient;
using Mc.Mall.Service.ContractModel.Fakes;
using Mc.Mall.Service.UnitTest.Common;

namespace Mc.Mall.Service.UnitTest.Service.Mock
{
    /// <summary>
    /// 商家单元测试-Mock
    /// </summary>
    [TestClass]
    public class ShopInfo_Service_Mock_Test : TestInit
    {
        /// <summary>
        /// 商家-查询（获取商家列表）
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Get_ShopList_Basic_Test()
        {
            var result = new GetShopListResponse();

            var getShopListRequest = new GetShopListRequest
            {
                MallID = 10008,
                IsGetPromtion = true
            };

            using (ShimsContext.Create())
            {
                #region Arrange

                //MallCategoryRepository->Get
                ShimShopRepo.AllInstances.GetShopListInt64NullableOfInt32StringInt32NullableOfShopTypeNullableOfInt32 = async (shopRepo, mallID, floorID, keyword, count, shopType, blockID) =>
                  await Task.Run(() =>
                  {
                      var shopList = new List<Shop> {
                          new Shop{
                              ID = 100451400,
                              Name = "单元测试商家",
                          },
                          new Shop{
                              ID = 100451401,
                              Name = "单元测试商家1",
                          }
                      };

                      return shopList;
                  });

                //卡券客户端
                //CouponClient->GetCVRByMallIDAndShopIDList
                CouponApiTestBiz.GetCVRByMallIDAndShopIDList();

                //PromotionRepo->GetPromotionList
                ShimPromotionRepo.AllInstances.GetPromotionListInt64ListOfInt64 = async (promotionRepo, mallID, cardList) =>
                  await Task.Run(() =>
                  {
                      var promList = new List<Promotion>{
                        new Promotion {
                            ID =1,
                            Name ="优惠"
                        },
                        new Promotion {
                            ID =1,
                            Name ="优惠1"
                        }
                      };

                      return promList;
                  });

                #endregion

                #region Act

                result = await ShopInfoService.GetShopList(getShopListRequest);

                #endregion
            }

            #region Assert

            Assert.AreEqual(true, result.Data.Exists(o => o.ShopID == 100451400));

            #endregion
        }

        /// <summary>
        /// 商家-查询（获取单个商家）
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Get_ShopInfo_Basic_Test()
        {
            var result = new GetShopInfoResponse();

            var getShopInfoRequest = new GetShopInfoRequest
            {
                MallID = 10008,
                ShopID = 1004514001
            };

            using (ShimsContext.Create())
            {
                #region Arrange

                //Shop Repository->GetShop
                Func<Mc.Mall.Entity.Shop> GetShop = () =>
                {
                    var shop = new Mc.Mall.Entity.Shop
                    {
                        ID = 1004514001,
                        Name = "单元测试商家22",
                    };

                    return shop;
                };
                MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.Shop, long>.GetByExpressionAsync(GetShop);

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

                //MallCategoryRepository->Get
                ShimMallCategoryRepo.AllInstances.GetInt64Int32StatusInt32 = async (mallCategoryRepo, mallID, code, status, level) =>
                  await Task.Run(() =>
                  {
                      var mallCategory = new MallCategory
                      {
                          ID = 1,
                          Name = "餐饮",
                          Color = "FFFFFF"
                      };

                      return mallCategory;
                  });

                #endregion

                #region Act

                result = await ShopInfoService.GetShopInfo(getShopInfoRequest);

                #endregion
            }

            #region Assert

            Assert.AreEqual(1004514001, result.Data.ShopID);

            #endregion
        }


        /// <summary>
        /// 商家-新增
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Insert_ShopInfo_Basic_Test()
        {
            var result = new AddShopFieldResponse();

            var addShopFieldRequest = new AddShopFieldRequest
            {
                MallID = 10008,
                ShopCode = "unt1234567890",
                Name = "单元测试新增商家",
                ShopFloorList = new List<Mc.Mall.Service.ContractModel.ShopFloor>() {
                        new Mc.Mall.Service.ContractModel.ShopFloor{ FloorID=0,FloorName="F1"},
                        new Mc.Mall.Service.ContractModel.ShopFloor{ FloorID=1,FloorName="F2"}
                },
                CommercialTypeID = 1,
                CommercialTypeName = "娱乐",
                SubCommercialTypeID = 101,
                SubCommercialTypeName = "电影"
            };

            using (ShimsContext.Create())
            {
                #region Arrange

                //Shop Repository->GetShop
                ShopTestBiz.GetShopNull();

                //MallCategory Repository->GetCommercialList
                MallCategoryTestBiz.GetCommercialList();

                //Shop Repository->Insert
                ShopTestBiz.InsertShop();

                #endregion

                //Act（一定要包含在ShimsContext上下文中）
                result = await new ShopInfoService().AddShopField(addShopFieldRequest);
            }

            //Assert
            Assert.AreEqual("unt1234567890", result.Data.ShopCode);
        }

        /// <summary>
        /// 商家-更新（楼层数据）
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Update_ShopInfo_Basic_Test()
        {
            var result = new ResponseModel();

            var updateShopInfoRequest = new UpdateShopInfoRequest
            {
                MallID = 10008,
                ShopID = 1004514,
                ShopFloorList = new List<Mc.Mall.Service.ContractModel.ShopFloor>() {
                        new Mc.Mall.Service.ContractModel.ShopFloor{ FloorID=0,FloorName="F1"},
                        new Mc.Mall.Service.ContractModel.ShopFloor{ FloorID=1,FloorName="F2"}
                }
            };

            using (ShimsContext.Create())
            {
                //构造Mock
                ShimResponseModel.Constructor = (model) =>
                {
                    model.Code = -1;
                    model.Message = "失败";
                };

                //方法Mock
                ShimShopRepo.AllInstances.UpdateShopFloorInt64Int64ListOfShopFloor = async (shopRepo, mallID, shopID, floorList) =>
                  await Task.Run(() =>
                  {
                      //无返回值
                  });


                //Act（一定要包含在ShimsContext上下文中）
                result = await ShopInfoService.UpdateShopInfo(updateShopInfoRequest);
            }

            //Assert
            Assert.AreEqual(-1, result.Code);
        }

        /// <summary>
        /// 商家-删除
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Delete_ShopInfo_Basic_Test()
        {
            var result = new ResponseModel();

            var updateShopInfoRequest = new UpdateShopInfoRequest
            {
                MallID = 10008,
                ShopID = 1004514
            };

            using (ShimsContext.Create())
            {
                //Arrange
                ShimShopRepo.AllInstances.UpdateShopFloorInt64Int64ListOfShopFloor = async (shopRepo, mallID, shopID, floorList) =>
                  await Task.Run(() =>
                  {
                      //无返回值
                  });

                //Act（一定要包含在ShimsContext上下文中）
                result = await ShopInfoService.UpdateShopInfo(updateShopInfoRequest);
            }

            //Assert
            Assert.AreEqual(1, result.Code);
        }



    }
}
