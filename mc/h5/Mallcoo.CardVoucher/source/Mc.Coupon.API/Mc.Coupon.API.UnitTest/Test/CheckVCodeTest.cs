using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.HostCore.Core;
using Mc.Coupon.API.Service;
using Mc.Coupon.API.Service.Operating;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.UnitTest
{
    /// <summary>
    /// 券检查 测试
    /// </summary>
    [TestClass]
    public class CheckVCodeTest
    {

        [TestInitialize]
        public void TestBefore()
        {
            //Startup.InitForClass();
        }

        /// <summary>
        /// 券检查 标准测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CheckVCode()
        {
            CheckVCodeParam request = CheckVCode_GetRequest();

            APIResponse<CheckVCodeModel> response = await CheckVCodeService.GetInstance.CheckVCode(request, WebConfig.CheckVCode_API_MAXData);

            Assert.IsTrue(CheckVCode_CheckResponse(response));
        }

        private CheckVCodeParam CheckVCode_GetRequest()
        {
            CheckVCodeParam request = new CheckVCodeParam()
            {
                MallID = TestConfig.MALL_ID,
                ShopID = TestConfig.USE_SHOP_ID,
                VCode = PubData.UseCoupon_Standard_VCodeList.FirstOrDefault().VCode
            };

            return request;
        }

        private bool CheckVCode_CheckResponse(APIResponse<CheckVCodeModel> response)
        {
            if (response.Code != ClientCode.APIClientCode.Success)
            {
                return false;
            }
            if (response.Data == null || response.Data.CouponInfos == null || response.Data.CouponInfos.Count < 1)
            {
                return false;
            }

            return true;
        }
    }
}
