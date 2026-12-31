using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.HostCore.Core;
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
    /// 撤销核销测试
    /// </summary>
    [TestClass]
    public class CancelUseCouponTest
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

        /// <summary>
        /// 撤销核销 测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CancelVerifi()
        {
            CancelVerifiParam request = CancelVerifi_GetRequest();

            APIResponse<CancelVerifiModel> response = await ocService.CancelVerifi(request, WebConfig.BatchAPIMaxCount);

            Assert.IsTrue(CancelVerifi_CheckResponse(response));
        }

        private CancelVerifiParam CancelVerifi_GetRequest()
        {
            CancelVerifiParam request = new CancelVerifiParam()
            {
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangePeople = TestConfig.OPERATOR_NAME,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                CouponInfoList = new List<CouponInfo_CancelVerifiParam>()
            };
            foreach (var vcodeModel in PubData.UseCoupon_Standard_VCodeList)
            {
                request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
                {
                    MallID = TestConfig.MALL_ID,
                    CancelDesc = "unittest",
                    CancelTypeList = new List<CardVoucher.Enum.CancelType>() { CardVoucher.Enum.CancelType.Orther },
                    VCode = vcodeModel.VCode
                });
            }

            return request;
        }

        private bool CancelVerifi_CheckResponse(APIResponse<CancelVerifiModel> response)
        {
            if (response.Code != ClientCode.APIClientCode.Success)
            {
                return false;
            }
            if (response.Data == null || response.Data.CouponInfoList == null)
            {
                return false;
            }

            foreach (var cancelModel in response.Data.CouponInfoList)
            {
                if (!cancelModel.IsSuccess)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
