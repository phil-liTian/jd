using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.ContractModel;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol;
using Mc.CardVoucher.ContractModel.DTO.Lapp;
using System.Collections.Generic;
using Mc.CardVoucher.Service.Client;

namespace Mc.CardVoucher.Service.UnitTest
{
    [TestClass]
    public class SendCouponUnitTest
    {
        #region 初始化

        /// <summary>
        /// 发券服务
        /// </summary>
        private static SendCouponService scService = new SendCouponService();

        /// <summary>
        /// 主动发券
        /// </summary>
        private static OfflineCouponService offService = new OfflineCouponService();

        private static PutInCouponManageService picmService = new PutInCouponManageService();

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SendCouponUnitTest()
        {
            //初始化配置系统客户端
            Mc.Config.Service.Client.ConfigAPIClient.Init(new RpcHttpClient(WebConfig.Service_Config));
            Mc.Config.Service.Client.ConfigAPIClient.FileAddress = AppDomain.CurrentDomain.BaseDirectory + "config.json";
            //初始化屈博用户中心接口
            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_User));
            //初始化UniqueCode服务
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(WebConfig.Service_UCode);
            //初始化OPService
            Mc.OPService.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_OPService));

            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(WebConfig.Service2_Coupon));
        }

        #endregion
        [TestMethod]
        public async Task OffTest()
        {
            //GetListByMSID(long ? shopid, long ? mallid, long ? uid)
            var list=await offService.GetListByMSID(null, 10010, 18271);
            Assert.IsTrue(list.Count>0);
        }

        //[TestMethod]
        //public async Task OffList()
        //{
        //    var param = new GetCouponRuleList_LappParam();
        //    param.mallID = 10010;
        //    param.userID = 1002195;
        //    var putList = new List<long>();
        //    putList.Add(2564);
        //    putList.Add(2563);
        //    putList.Add(2562);
        //    param.idList = putList;
        //    var result = await picmService.GetCouponRuleList(param.mallID, param.userID, param.idList);

        //    Assert.AreEqual(result.Code, Enum.Code.Success);

        //}


        #region 发券接口

        /// <summary>
        /// 发券接口
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task SendCoupon()
        {
            var param = new SendCouponParam();
            param.CreateID = 18355;
            param.CreateName = "bjxd3";
            param.MallID = 10008;
            //param.PICMID = 321;
            param.PICMID = 1709;
            var result = await scService.SendCoupon(param);
            Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        #endregion

        #region 微信回调发券接口

        /// <summary>
        /// 微信回调发券接口
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task WXCallbackToSendCoupon()
        {
            var param = new WXCallbackToSendCouponParam();
            param.MallID = 10008;
            param.QrID = "10008_100_10079305";
            param.UID = 1002924;

            var article = new Article();
            article.Description = WebConfig.SendCoupon_WXCallback_Desc;
            article.PicUrl = WebConfig.SendCoupon_WXCallback_PicUrl;
            article.Title = WebConfig.SendCoupon_WXCallback_Title;
            article.Url = WebConfig.Site_MP_Home + WebConfig.SendCoupon_WXCallback_Url;
            var result = await scService.WXCallbackToSendCoupon(param, article);
            Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        #endregion

        #region 通过发券ID查询券模板信息接口

        /// <summary>
        /// 通过发券ID查询券模板信息接口
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task GetCardVoucherRuleBySCIID()
        {
            var param = new GetCardVoucherRuleBySCIIDParam();
            param.SCIID = "57c53376bb14f10ce8a47be7";
            var result = await scService.GetCardVoucherRuleBySCIID(param);
            Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        #endregion

        #region 猫管家发券接口

        /// <summary>
        /// 猫管家发券接口
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task GetCoupon_MG()
        {
            var param = new GetCoupon_MGParam();
            param.SCIID = "749a9210c8a58323";
            param.CardNo = "2017241";
            param.GetOPType = Enum.OPType.WeiXin;
            param.Mobile = "13641726191";
            param.NickName = "Allen";
            param.UserID = 1038117;
            param.UserName = "";
            param.Type = 2;


            string host = "http://Coupon.Service-t.Mallcoo.cn/";
            //host = "http://127.0.0.1:9092/";
            var rpcHttpClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(host, timeout: 600000);
            APIClient.Init(rpcHttpClient);

            var result = APIClient.GetInstance.GetCoupon_MGSync(param);

           

            //var result = await scService.GetCoupon_MG(param);
            //Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        #endregion

        /// <summary>
        /// 开放平台券核销接口
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task UseCoupon_OpenAPI()
        {

        }
    }
}
