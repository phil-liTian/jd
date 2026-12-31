using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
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
    /// 券作废 测试
    /// </summary>
    [TestClass]
    public class CouponInvalidTest
    {
        /// <summary>
        /// 券操作服务
        /// </summary>
        public static OperatingCouponService ocService;

        [TestInitialize]
        public void TestBefore()
        {
            //Startup.InitForClass();

            ocService = new OperatingCouponService();
        }

        #region 券作废 标准流程 测试
        /// <summary>
        /// 券作废 标准流程 测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CouponInvalid_Standard()
        {
            CancelByBusinessIDParam request = CouponInvalid_Standard_GetRequest();

            APIResponse<List<CancelByBusinessIDModel>> response = await ocService.CancelByBusinessID(request);

            Assert.IsTrue(CouponInvalid_Standard_CheckResponse(response));
        }

        private CancelByBusinessIDParam CouponInvalid_Standard_GetRequest()
        {
            CancelByBusinessIDParam request = new CancelByBusinessIDParam()
            {
                MallID = TestConfig.MALL_ID,
                //UID = PubData.Send_UserID,
                BussinessID = PubData.Send_BusinessID,
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                ChangePeople = TestConfig.OPERATOR_NAME,
                IsAllSuccess = false
            };

            return request;
        }

        private bool CouponInvalid_Standard_CheckResponse(APIResponse<List<CancelByBusinessIDModel>> response)
        {
            if (response.Code != ClientCode.APIClientCode.Success || response.Data == null)
            {
                return false;
            }

            foreach (var invalidModel in response.Data)
            {
                if (invalidModel.Code != ClientCode.APIClientCode.Success)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion

        #region 券作废 失败流程 测试
        /// <summary>
        /// 券作废 失败流程 测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CouponInvalid_Fail()
        {
            CancelByBusinessIDParam request = CouponInvalid_Fail_GetRequest();

            APIResponse<List<CancelByBusinessIDModel>> response = await ocService.CancelByBusinessID(request);

            Assert.IsTrue(CouponInvalid_Fail_CheckResponse(response));
        }

        private CancelByBusinessIDParam CouponInvalid_Fail_GetRequest()
        {
            CancelByBusinessIDParam request = new CancelByBusinessIDParam()
            {
                MallID = TestConfig.MALL_ID,
                //UID = PubData.Send_UserID,
                BussinessID = PubData.Send_BusinessID + "a",//让券作废失败
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                ChangePeople = TestConfig.OPERATOR_NAME,
                IsAllSuccess = true
            };

            return request;
        }

        private bool CouponInvalid_Fail_CheckResponse(APIResponse<List<CancelByBusinessIDModel>> response)
        {
            if (response.Code == ClientCode.APIClientCode.Success)
            {
                return false;
            }

            foreach (var invalidModel in response.Data)
            {
                if (invalidModel.Code == ClientCode.APIClientCode.Success)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion
    }
}
