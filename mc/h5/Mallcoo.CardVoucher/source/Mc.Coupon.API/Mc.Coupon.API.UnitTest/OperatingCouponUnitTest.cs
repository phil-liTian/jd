using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raven.Rpc.HttpProtocol;
using System.Threading.Tasks;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Client.V1;
using System.Collections.Generic;

namespace Mc.Coupon.API.UnitTest
{
    /// <summary>
    /// 券操作接口单元测试
    /// </summary>
    [TestClass]
    public class OperatingCouponUnitTest
    {
        public OperatingCouponUnitTest()
        {
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient("http://coupon3.service-t.mallcoo.cn/"));
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Use()
        {
            var param = new UseCouponParam();
            param.ChangeChannel = CouponChangeChannelV2.Incentive;
            //param.ChangePlatform = CouponChangePlatformV2.Web;
            param.ChangePlatform = (CouponChangePlatformV2)CouponChangePlatform.Lapp;
            param.IsAllSuccess = true;
            param.MallID = 10010;
            param.MallName = "jxd测试商场 test(自动化脚本)";
            #region 商场券核销
            param.OperatorID = 18342;
            param.OperatorName = "bjxd1";
            param.UseInfoList = new System.Collections.Generic.List<UseCoupon_Input>();
            param.UseInfoList.Add(new UseCoupon_Input() { VCode = "957015814350044" });
            param.UseInfoList.Add(new UseCoupon_Input() { VCode = "957017470435181" });
            #endregion
            #region 商户券核销
            //param.UseShopID = 1000086;
            //param.UseShopName = "森马";
            //param.OperatorID = 18343;
            //param.OperatorName = "bjxd2";
            //param.UseInfoList = new System.Collections.Generic.List<UseCoupon_Input>();
            //param.UseInfoList.Add(new UseCoupon_Input() { VCode = "957014087481088" });
            //param.UseInfoList.Add(new UseCoupon_Input() { VCode = "957018535174668" });
            #endregion

            var result = await CouponAPIClient.GetInstance.Use(param);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(result));
            Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);
        }

        /// <summary>
        /// 发券
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task Send()
        {
            //var param = new SendCouponParam();
            //param.ChangeChannel = CouponChangeChannelV2.Incentive;
            //param.ChangePlatform = CouponChangePlatformV2.Web;
            //param.IsAllSuccess = false;
            //param.MallID = 10010;
            //param.ReceiveState = ReceiveState.Receive;
            //param.UserList = new List<SendCoupon_UserInfo>();

            //param.SendType = OperationMethod.Mall;

            //param.UserList.Add(
            //    new SendCoupon_UserInfo()
            //    {
            //        BussinessID = "MZ17062710120100052",
            //        TraceID = "3a0578ed958a4664b4d3685a691eb5b6",
            //        PICMID = 3041,
            //        UserID = 1192182,
            //        UserName = "",
            //        NickName = "may，啦啦波，大悦城",
            //        CardNo = "20170000000012",
            //        Mobile = "15002193842"
            //    });
            //var result = await CouponAPIClient.GetInstance.SendCoupon(param);
            //System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(result));
            //Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);


            var param = new SendCouponParam();
            param.ChangeChannel = CouponChangeChannelV2.MallManager;
            param.ChangePlatform = CouponChangePlatformV2.WiXin;
            param.IsAllSuccess = false;
            param.MallID = 10057;
            param.ReceiveState = ReceiveState.Receive;
            param.UserList = new List<SendCoupon_UserInfo>();

            param.SendType = OperationMethod.Mall;

            param.UserList.Add(
                new SendCoupon_UserInfo()
                {
                    BussinessID = "1289",
                    TraceID = "759fd222d7fe4c34",
                    PICMID = 3862,
                    UserID = 1193041,
                    UserName = "",
                    NickName = "前进者",
                    CardNo = "",
                    Mobile = "13007567542"
                });
            var result = await CouponAPIClient.GetInstance.SendCoupon(param);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(result));
            Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);
        }

        #region 券撤销核销相关接口测试

        /// <summary>
        /// 券撤销核销
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CancelVerifi()
        {
            var request = new CancelVerifiParam()
            {
                ChangeChannel = CouponChangeChannelV2.Incentive,
                ChangePlatform = CouponChangePlatformV2.Web,
                ChangePeople = "Mallcood8c44",
                ChangePeopleID = 1002495,
                IsAllowCouponConfig = false
            };
            request.CouponInfoList = new List<CouponInfo_CancelVerifiParam>();
            #region 商场券撤销核销
            //request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            //{
            //    CancelDesc = "测试",
            //    CancelTypeList = new List<CancelType>() { CancelType.Fault },
            //    MallID = 10010,
            //    UserID = 1002495,
            //    VCode = "957015814350044"
            //});
            //request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            //{
            //    CancelDesc = "测试",
            //    CancelTypeList = new List<CancelType>() { CancelType.Fault },
            //    MallID = 10010,
            //    UserID = 1002495,
            //    VCode = "957017470435181"
            //});
            #endregion
            #region 商户券撤销核销
            request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            {
                CancelDesc = "测试",
                CancelTypeList = new List<CancelType>() { CancelType.Fault },
                MallID = 10010,
                UserID = 1002495,
                VCode = "957014087481088"
            });
            request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            {
                CancelDesc = "测试",
                CancelTypeList = new List<CancelType>() { CancelType.Fault },
                MallID = 10010,
                UserID = 1002495,
                VCode = "957018535174668"
            });
            #endregion
            var response = await CouponAPIClient.GetInstance.CancelVerifi(request);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response));
            Assert.IsTrue(response.Code == ClientCode.APIClientCode.Success);
        }

        /// <summary>
        /// 券撤销核销Check
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CancelVerifiCheck()
        {
            var request = new CancelVerifiParam()
            {
                ChangeChannel = CouponChangeChannelV2.Incentive,
                ChangePlatform = CouponChangePlatformV2.Web,
                ChangePeople = "Mallcood8c44",
                ChangePeopleID = 1002495,
                IsAllowCouponConfig = false
            };
            request.CouponInfoList = new List<CouponInfo_CancelVerifiParam>();
            #region 商场券撤销核销
            //request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            //{
            //    CancelDesc = "测试",
            //    CancelTypeList = new List<CancelType>() { CancelType.Fault },
            //    MallID = 10010,
            //    UserID = 1002495,
            //    VCode = "957015814350044"
            //});
            //request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            //{
            //    CancelDesc = "测试",
            //    CancelTypeList = new List<CancelType>() { CancelType.Fault },
            //    MallID = 10010,
            //    UserID = 1002495,
            //    VCode = "957017470435181"
            //});
            #endregion
            #region 商户券撤销核销
            request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            {
                MallID = 10010,
                VCode = "957014087481088"
            });
            request.CouponInfoList.Add(new CouponInfo_CancelVerifiParam()
            {
                MallID = 10010,
                VCode = "957018535174668"
            });
            #endregion
            var response = await CouponAPIClient.GetInstance.CancelVerifiCheck(request);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response));
            Assert.IsTrue(response.Code == ClientCode.APIClientCode.Success);
        }

        #endregion

        /// <summary>
        /// 券领取撤销
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CancelByBusinessID()
        {
            var request = new CancelByBusinessIDParam()
            {
                BussinessID = "MZ17061510010100022",
                ChangeChannel = CouponChangeChannelV2.Incentive,
                ChangePlatform = CouponChangePlatformV2.Web,
                ChangePeople = "Mallcood8c44",
                ChangePeopleID = 1002495,
                MallID = 10010,
                UID = 1002495
            };
            var response = await CouponAPIClient.GetInstance.CancelByBusinessID(request);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response));
            Assert.IsTrue(response.Code == ClientCode.APIClientCode.Success);
        }

        /// <summary>
        /// 券口令核销
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task PasswordUseSync()
        {
            var request = new PasswordUseParam()
            {
                ChangeChannel = CouponChangeChannelV2.Incentive,
                ChangePlatform = CouponChangePlatformV2.Web,
                MallID = 10010,
                MallName = "jxd测试商场 test(自动化脚本)",
                UserID = 1002495,
                VCode = "957012999181105",
                Password = "jxd&123"
            };
            var response = await CouponAPIClient.GetInstance.PasswordUseAsync(request);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response));
            Assert.IsTrue(response.Code == ClientCode.APIClientCode.Success);
        }

        /// <summary>
        /// 删除券
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task DeleteAsync()
        {
            var request = new DeleteParam()
            {
                ChangeChannel = CouponChangeChannelV2.Incentive,
                ChangePlatform = CouponChangePlatformV2.Web,
                ChangePeople = "Mallcood8c44",
                ChangePeopleID = 1002495,
                CouponID = 417798,
                MallID = 10010,
                UserID = 1002495
            };
            var response = await CouponAPIClient.GetInstance.DeleteAsync(request);
            System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response));
            Assert.IsTrue(response.Code == ClientCode.APIClientCode.Success);
        }

        /// <summary>
        /// 通过商场ID+券规则ID批量查询券规则接口
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task CVRByMallIDAndIDsAsync()
        {
            var request = new ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam() {
                  CVRSearchList = new List<ContractModel.DTO.V1.QueryCVR.CVRSearch>()
            };
            request.CVRSearchList.Add(new ContractModel.DTO.V1.QueryCVR.CVRSearch() { CVRID = 1283,MallID = 10008 });
            request.CVRSearchList.Add(new ContractModel.DTO.V1.QueryCVR.CVRSearch() { CVRID = 1282, MallID = 10008 });
            request.CVRSearchList.Add(new ContractModel.DTO.V1.QueryCVR.CVRSearch() { CVRID = 1272, MallID = 10010 });
            try
            {
                var response = await CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(request);
                System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response));
                Assert.IsTrue(response.Code == ClientCode.APIClientCode.Success);
            }
            catch(Exception ex)
            {
                ;
            }
        }
    }
}
