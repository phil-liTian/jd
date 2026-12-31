using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mc.CardVoucher.MP.Service;
using Raven.Rpc.HttpProtocol;
using System.Threading.Tasks;
using Mc.CardVoucher.ContractModel;
using System.Collections.Generic;
using Mc.CardVoucher.MP.Service.Basic;
using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;

namespace Mc.CardVoucher.Service.UnitTest
{
    [TestClass]
    public class CatManageSend
    {
        /// <summary>
        /// 
        /// </summary>
        private static CatSendCouponService cscService = null;
        /// <summary>
        /// 冻结解冻
        /// </summary>
        private static CatOptCouponService catOptSer = null;

        /// <summary>
        /// 券状态变更服务
        /// </summary>
        private static CouponsStateChangeService cscSer = null;
        private static CardVoucherInfoService cviService = null;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatManageSend()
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
            //初始化OPService
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(WebConfig.Service2_Coupon));

            cscService = new CatSendCouponService();
            catOptSer = new CatOptCouponService();
            cscSer = new CouponsStateChangeService();
            cviService = new CardVoucherInfoService();
        }

        [TestMethod]
        public async Task CXHX()
        {
            CancelVerificationParam param = new CancelVerificationParam();
            param.ChangeChannel = Enum.CouponChangeChannel.MP;
            param.ChangePeople = "Test";
            param.ChangePeopleID = 47777;
            param.ChangePlatform = Enum.CouponChangePlatform.MP;

            var infoParaList = new List<CouponInfo_CancelVerification_Param>();
            CouponInfo_CancelVerification_Param infoPara = new CouponInfo_CancelVerification_Param();
            infoPara.CancelDesc = "单元测试";
            infoPara.CancelTypeList = new List<Enum.CancelType>();
            infoPara.MallID = 10008;
            infoPara.UserID = 1182949;
            infoPara.VCode = "957031378705610";
            infoParaList.Add(infoPara);

            param.CouponInfoList = infoParaList;

            //var ss=await cscSer.CancelVerification(param, 50);
        }

        [TestMethod]
        public async Task ggd()
        {
            //OperatingPutInStoreCount
            var opPutList = new List<ContractModel.PutInCoupon>();
            PutInCoupon en = new PutInCoupon();
            en.CardVoucherRuleID = 1062;
            en.CreateID = 0;
            en.EDMaxGet = 0;
            en.EPMaxGet = 1;
            en.ID = 5519;
            en.IsEDMaxGetInfinite = true;
            en.IsEPMaxGetInfinite = false;
            en.MallID = 10010;
            en.PutInChannelID = 9;
            en.StoreCount = -1;
            en.ThirdPartyID = 1067;
            en.ThirdPartyItemID = "8f332ed3-ba07-499f-9c81-f1d237b388b5";
            en.ThirdPartyName = "teee";
            en.Type = Enum.CardVoucherType.ParkingTicket;
            en.UpdateID = 7144;
            en.UpdateName = "35";
            opPutList.Add(en);

            PutInCoupon entyty = new PutInCoupon();
            entyty.CardVoucherRuleID = 1062;
            entyty.CreateID = 0;
            entyty.EDMaxGet = 0;
            entyty.EPMaxGet = 1;
            entyty.ID = 5519;
            entyty.IsEDMaxGetInfinite = true;
            entyty.IsEPMaxGetInfinite = false;
            entyty.MallID = 10010;
            entyty.PutInChannelID = 9;
            entyty.StoreCount = -1;
            entyty.ThirdPartyID = 1067;
            entyty.ThirdPartyItemID = "8f332ed3-ba07-499f-9c81-f1d237b388b5";
            entyty.ThirdPartyName = "teee";
            entyty.Type = Enum.CardVoucherType.ParkingTicket;
            entyty.UpdateID = 7144;
            entyty.UpdateName = "35";
            opPutList.Add(entyty);

            //Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingPutInStoreCount(opPutList);
            await cviService.OperatingPutInStoreCount(opPutList);
        }

        /// <summary>
        /// 获取2.0券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [TestMethod]
        public async Task GetCouponList()
        {
            SelCouponListParam param = new SelCouponListParam();
            param.MallID = 10010;
            param.UserID = 18343;
            param.ShopID = 1000036;
            var result = await cscService.GetCouponList(param);
            Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        /// <summary>
        /// 冻结券
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task FrozenStock()
        {
            SelCouponParam param = new SelCouponParam();
            #region 拼接参数
            param.IsLTQrCode = false;
            param.MallID = 10010;
            param.Minutes = 10;
            param.UserID = 19304;
            param.UserName = "Allen";

            var list = new List<OptCouponParam>();
            var model = new OptCouponParam();
            model.CVRID = 1121;
            model.ID = 28;
            model.MallID = 10008;
            model.OptNumber = 5;
            model.PICMID = 22;
            list.Add(model);
            //model = new OptCouponParam();
            //model.CVRID = 942;
            //model.ID = 22;
            //model.MallID = 10010;
            //model.OptNumber = 2;
            //model.PICMID = 2563;
            //list.Add(model);
            //model = new OptCouponParam();
            //model.CVRID = 967;
            //model.ID = 21;
            //model.MallID = 10010;
            //model.OptNumber = 2;
            //model.PICMID = 2562;
            //list.Add(model);

            param.OptCouponList = list;
            #endregion
            var result = await catOptSer.FrozenStock(param: param);
            Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        /// <summary>
        /// 解冻
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task ResetFrozenStock()
        {
            var param = new SelResetFrozenStock();
            param.ID = 1;
            param.MallID = 10008;
            var result = await catOptSer.ResetFrozenStock(param: param);
            Assert.AreEqual(result.Code, Enum.Code.Success);

        }

        /// <summary>
        /// 确认页面
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task SureCallbackToCatManager()
        {
            var param = new SureCallbackToCatManagerParam();
            param.MallID = 10008;
            param.IsMobile = true;
            param.CardOrPhone = "13641726191";
            param.ID = 391;

            var result = await catOptSer.GetUserWithCoupon(param: param);

            Assert.AreEqual(result.Code, Enum.Code.Success);
        }

        /// <summary>
        /// 收券列表
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task List()
        {
            string guid = "GDDDTEESDGSGSDG";
            WXCallbackToCatManagerParam param = new WXCallbackToCatManagerParam();
            param.GUID = guid;
            param.ID = 60;
            param.MallID = 10008;
            param.UID = 1183064;
            var result=await catOptSer.GetReceiveList_Lapp(param: param);

            Assert.AreEqual(result.Code, Enum.Code.Success);

        }

        [TestMethod]
        public async Task WXList()
        {
            var param = new CallbackToCatManagerParam();
            param.MallID = 10008;
            param.QrID = "10010_110_12448597";
            param.OpenID = "oIQJF1d-m-pRmd-rWqQETH2GJOXQ";
            param.UID = 0;

            var article = new Article();
            string guid = "asdfasdfasgw2fasdf";
            //article.Description = WebConfig.SendCoupon_WXCallback_Desc;
            article.PicUrl = WebConfig.SendCoupon_WXCallback_PicUrl;
            article.Title = "恭喜您已获得优惠券,感慨点击领取吧!";
            article.Url = "http://m-t.mallcoo.cn/a/coupon/10008/MyCoupon/getCouponList/?id={0}&amp;guid={1}";

            var result = await catOptSer.WXCallbackToCatManager(param: param,article: article, guid:guid);

            Assert.AreEqual(result.Code, Enum.Code.Success);
            //
        }


        /// <summary>
        /// 确认发券
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task ConfirmGrant()
        {
            var param = new CatGrantCouponParam();
            param.MallID = 10057;
            param.ID = 1741;
            param.IsSPMallUser = false;
            param.ShopName = "3.16测试商户";
            param.UserID = 1192599;
            param.NickName = "Allen";
            param.CardNumber = "20170010000150";
            param.PhoneNumber = "13641726191";
            param.OperatorID = 18355;
            param.OperatorName = "bjxd3";
            

            var result = await catOptSer.SendCoupon(param: param);

            Assert.AreEqual(result.Code, Enum.Code.Success);


        }

        /// <summary>
        /// 全部领取
        /// </summary>
        /// <returns></returns>
        [TestMethod]
        public async Task ReceveAllCoupon()
        {
            var param = new CatGrantCouponParam();
            param.ID = 396;
            param.MallID = 10008;
            param.GUID = "813f070e5754b0f";
            param.PhoneNumber = "13641726191";
            param.NickName = "2017241";
            param.UserID = 1038117;
            param.CardNumber = "2017241";
            param.OperatorID = 0;
            param.OperatorName = "";
            var result = await catOptSer.ReceiveCoupon(param);
            Assert.AreEqual(result.Code, Enum.Code.Success);

        }


        [TestMethod]
        public async Task SelOptCouponList()
        {
            SelResetFrozenStock param = new SelResetFrozenStock();
            param.ID = 29;
            param.MallID = 10008;

            var result=await catOptSer.GetOptCouponList(param: param);
        }

    }
}
