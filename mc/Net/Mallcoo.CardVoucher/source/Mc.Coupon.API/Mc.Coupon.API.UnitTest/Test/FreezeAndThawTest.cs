using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon;
using Mc.Coupon.API.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.UnitTest
{
    /// <summary>
    /// 券冻结/解冻 测试
    /// </summary>
    [TestClass]
    public class FreezeAndThawTest
    {
        [TestInitialize]
        public void TestBefore()
        {
            //Startup.InitForClass();
        }

        #region 券冻结 测试
        /// <summary>
        /// 券冻结 测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Freeze()
        {
            FreezeAndThawParam request = Freeze_GetRequest();

            APIResponse<FreezeAndThawV2Model> response = await FreezeAndThawService.GetInstance.FreezeAndThawAllSuccess(request);

            Assert.IsTrue(Freeze_CheckResponse(response));
        }

        private FreezeAndThawParam Freeze_GetRequest()
        {
            FreezeAndThawParam request = new FreezeAndThawParam()
            {
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                ChangePeople = TestConfig.OPERATOR_NAME,
                IsFreeze = true,
                MallID = TestConfig.MALL_ID,
                //UserID = PubData.Send_UserID,
                BussinessID = PubData.Send_BusinessID
            };

            return request;
        }

        private bool Freeze_CheckResponse(APIResponse<FreezeAndThawV2Model> response)
        {
            if (response.Code != ClientCode.APIClientCode.Success)
            {
                return false;
            }

            return response.Data.IsSuccess;
        }
        #endregion

        #region 券解冻 测试
        /// <summary>
        /// 券解冻 测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Thaw()
        {
            FreezeAndThawParam request = Thaw_GetRequest();

            APIResponse<FreezeAndThawV2Model> response = await FreezeAndThawService.GetInstance.FreezeAndThawAllSuccess(request);

            Assert.IsTrue(Thaw_CheckResponse(response));
        }

        private FreezeAndThawParam Thaw_GetRequest()
        {
            FreezeAndThawParam request = new FreezeAndThawParam()
            {
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                ChangePeople = TestConfig.OPERATOR_NAME,
                IsFreeze = false,
                MallID = TestConfig.MALL_ID,
                //UserID = PubData.Send_UserID,
                BussinessID = PubData.Send_BusinessID
            };

            return request;
        }

        private bool Thaw_CheckResponse(APIResponse<FreezeAndThawV2Model> response)
        {
            if (response.Code != ClientCode.APIClientCode.Success)
            {
                return false;
            }

            return response.Data.IsSuccess;
        }
        #endregion

    }
}
