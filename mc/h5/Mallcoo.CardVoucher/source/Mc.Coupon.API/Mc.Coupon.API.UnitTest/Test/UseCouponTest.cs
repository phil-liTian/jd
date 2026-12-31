using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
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
    /// 核销券Test
    /// </summary>
    [TestClass]
    public class UseCouponTest
    {

        [TestInitialize]
        public void TestBefore()
        {
            //Startup.InitForClass();
        }


        #region 核销标准流程测试
        /// <summary>
        /// 核销标准流程测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task UseCoupon_Standard()
        {
            UseCouponParam useRequest = UseCoupon_Standard_GetRequest();

            APIResponse<UseCouponModel> useResponse = await UseCouponService.GetInstance.UseCoupon(useRequest);

            Assert.IsTrue(UseCoupon_Success_CheckResponse(useResponse));
        }

        /// <summary>
        /// 核销标准流程 获取入参对象
        /// </summary>
        /// <returns></returns>
        private UseCouponParam UseCoupon_Standard_GetRequest()
        {
            UseCouponParam useParam = new UseCouponParam()
            {
                MallID = TestConfig.MALL_ID,
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                IsAllSuccess = false,
                MallName = TestConfig.MALL_NAME,
                OperatorID = TestConfig.OPERATOR_ID,
                OperatorName = TestConfig.OPERATOR_NAME,
                UseShopID = TestConfig.USE_SHOP_ID,
                UseShopName = TestConfig.USE_SHOP_NAME,
                UseInfoList = PubData.UseCoupon_Standard_VCodeList
            };

            return useParam;
        }

        #region 核销成功结果处理
        /// <summary>
        /// 核销成功结果处理
        /// </summary>
        /// <param name="useResponse"></param>
        /// <returns></returns>
        private bool UseCoupon_Success_CheckResponse(APIResponse<UseCouponModel> useResponse)
        {
            if (useResponse.Code != ClientCode.APIClientCode.Success)
            {
                return false;
            }

            if (useResponse.Data == null || useResponse.Data.UseInfoList == null)
            {
                return false;
            }

            foreach (var useModel in useResponse.Data.UseInfoList)
            {
                if (useModel.Code != ClientCode.APIClientCode.Success)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion

        #endregion

        #region 核销失败流程测试
        /// <summary>
        /// 核销回滚流程测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task UseCoupon_Fail()
        {
            UseCouponParam useRequest = UseCoupon_Fail_GetRequest();

            APIResponse<UseCouponModel> useResponse = await UseCouponService.GetInstance.UseCoupon(useRequest);

            Assert.IsTrue(UseCoupon_Fail_CheckResponse(useResponse));
        }

        /// <summary>
        /// 核销失败流程 获取入参对象
        /// </summary>
        /// <returns></returns>
        private UseCouponParam UseCoupon_Fail_GetRequest()
        {
            UseCouponParam useParam = new UseCouponParam()
            {
                MallID = TestConfig.MALL_ID,
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                IsAllSuccess = true,
                MallName = TestConfig.MALL_NAME,
                OperatorID = TestConfig.OPERATOR_ID,
                OperatorName = TestConfig.OPERATOR_NAME,
                UseInfoList = new List<UseCoupon_Input>()
            };
            foreach (var vcodeModel in PubData.UseCoupon_Standard_VCodeList)
            {
                useParam.UseInfoList.Add(new UseCoupon_Input() { VCode = vcodeModel.VCode });
            }
            useParam.UseInfoList.FirstOrDefault().VCode += "a";//故意给一个不存在的VCode，让核销失败，走回滚逻辑

            return useParam;
        }

        #region 核销失败结果处理
        /// <summary>
        /// 核销失败结果处理
        /// </summary>
        /// <param name="useResponse"></param>
        /// <returns></returns>
        private bool UseCoupon_Fail_CheckResponse(APIResponse<UseCouponModel> useResponse)
        {
            if (useResponse.Code != ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
            {
                return false;
            }

            if (useResponse.Data == null || useResponse.Data.UseInfoList == null)
            {
                return false;
            }

            foreach (var useModel in useResponse.Data.UseInfoList)
            {
                if (useModel.Code == ClientCode.APIClientCode.Success)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion

        #endregion



    }
}
