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
    /// 发券测试
    /// </summary>
    [TestClass]
    public class SendCouponTest
    {
        private SendCouponService sendService;

        [TestInitialize]
        public void TestBefore()
        {
            //Startup.InitForClass();

            sendService = new SendCouponService();
        }

        #region 发券标准流程测试
        /// <summary>
        /// 发券标准流程测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task SendCoupont_Standard()
        {
            SendCouponParam sendRequest = SendCoupont_Standard_GetRequest();
            APIResponse<List<SendCouponModel>> sendResponse = await sendService.SendCoupon(sendRequest);

            Assert.IsTrue(SendCoupont_Success_CheckResponse(sendResponse));
        }

        /// <summary>
        /// 发券标准流程-获取方法入参
        /// </summary>
        /// <returns></returns>
        private SendCouponParam SendCoupont_Standard_GetRequest()
        {
            SendCouponParam sendRequest = new SendCouponParam()
            {
                GroupID = 0,
                MallID = TestConfig.MALL_ID,
                IsAllSuccess = false,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ReceiveState = CardVoucher.Enum.ReceiveState.Receive,
                ChangePeople = TestConfig.OPERATOR_NAME,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                UserList = new List<SendCoupon_UserInfo>()
            };

            PubData.Send_UserID = 2243816;
            PubData.Send_BusinessID = Guid.NewGuid().ToString("N");
            sendRequest.UserList.Add(new SendCoupon_UserInfo()
            {
                BussinessID = PubData.Send_BusinessID,
                TraceID = Guid.NewGuid().ToString("N"),
                PICMID = 18471, //商户核销
                UserID = PubData.Send_UserID
            });
            sendRequest.UserList.Add(new SendCoupon_UserInfo()
            {
                BussinessID = PubData.Send_BusinessID,
                TraceID = Guid.NewGuid().ToString("N"),
                PICMID = 18471, //商户核销
                UserID = PubData.Send_UserID
            });
            sendRequest.UserList.Add(new SendCoupon_UserInfo()
            {
                BussinessID = Guid.NewGuid().ToString("N"),
                TraceID = Guid.NewGuid().ToString("N"),
                PICMID = 18472, //商场核销
                UserID = 2243803
            });

            return sendRequest;
        }

        #endregion

        #region 发券失败流程测试
        /// <summary>
        /// 发券失败流程测试
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task SendCoupont_Failback()
        {
            SendCouponParam sendRequest = SendCoupont_Failback_GetRequest();
            APIResponse<List<SendCouponModel>> sendResponse = await sendService.SendCoupon(sendRequest);

            Assert.IsTrue(SendCoupont_Fail_CheckResponse(sendResponse));
        }

        /// <summary>
        /// 发券失败流程-获取方法入参
        /// </summary>
        /// <returns></returns>
        private SendCouponParam SendCoupont_Failback_GetRequest()
        {
            SendCouponParam sendRequest = new SendCouponParam()
            {
                GroupID = 0,
                MallID = TestConfig.MALL_ID,
                IsAllSuccess = true,
                ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web,
                ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.MP,
                ReceiveState = CardVoucher.Enum.ReceiveState.Receive,
                ChangePeople = TestConfig.OPERATOR_NAME,
                ChangePeopleID = TestConfig.OPERATOR_ID,
                UserList = new List<SendCoupon_UserInfo>()
            };
            sendRequest.UserList.Add(new SendCoupon_UserInfo()
            {
                BussinessID = Guid.NewGuid().ToString("N"),
                TraceID = Guid.NewGuid().ToString("N"),
                PICMID = 18458, //无库存
                UserID = 2243816
            });
            sendRequest.UserList.Add(new SendCoupon_UserInfo()
            {
                BussinessID = Guid.NewGuid().ToString("N"),
                TraceID = Guid.NewGuid().ToString("N"),
                PICMID = 18472, //商场核销
                UserID = 2243803
            });

            return sendRequest;
        }

        #endregion

        #region 发券成功 结果校验
        /// <summary>
        /// 发券成功 结果校验【通用】
        /// </summary>
        /// <param name="response">发券方法返回值</param>
        /// <returns></returns>
        private bool SendCoupont_Success_CheckResponse(APIResponse<List<SendCouponModel>> response)
        {
            if (response.Code != ClientCode.APIClientCode.Success)
            {
                return false;
            }

            PubData.UseCoupon_Standard_VCodeList = new List<UseCoupon_Input>();
            foreach (var sendModel in response.Data)
            {
                //将发成功的券码保存起来，用于核销使用
                if (sendModel.PICMID == "18471")
                {
                    System.Diagnostics.Trace.WriteLine("VCode：" + sendModel.VCode);
                    PubData.UseCoupon_Standard_VCodeList.Add(new UseCoupon_Input() { VCode = sendModel.VCode });
                }

                if (sendModel.Code != ClientCode.APIClientCode.Success)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion

        #region 发券失败 结果校验
        /// <summary>
        /// 发券成功 结果校验【通用】
        /// </summary>
        /// <param name="response">发券方法返回值</param>
        /// <returns></returns>
        private bool SendCoupont_Fail_CheckResponse(APIResponse<List<SendCouponModel>> response)
        {
            if (response.Code != ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
            {
                return false;
            }

            foreach (var sendModel in response.Data)
            {
                if (sendModel.Code == ClientCode.APIClientCode.Success)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion
    }
}
