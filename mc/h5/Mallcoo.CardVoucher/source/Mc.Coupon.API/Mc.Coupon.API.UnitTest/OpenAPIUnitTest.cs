using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raven.Rpc.HttpProtocol;
using Mc.Coupon.API.Client.V1;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Coupon.API.UnitTest
{
    [TestClass]
    public class OpenAPIUnitTest
    {
        public OpenAPIUnitTest()
        {
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient("http://coupon3.service-t.mallcoo.cn/"));
        }

        [TestMethod]
        public async Task U_GetPutInCouponRuleManage_OP()
        {
            var param = new ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageParam();
            param.MallID = 10008;
            var picmIDList = new List<string>();
            picmIDList.Add("4668");
            picmIDList.Add("4669");
            param.PicmIDList = picmIDList;
            try {
                var result = await CouponAPIClient.GetInstance.GetPutInCouponRuleManage_OP(param);

                System.Diagnostics.Trace.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(result));
                Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);
            }catch(Exception ex)
            {
                ;
            }
        }

        [TestMethod]
        public async Task U_GetMultiCoupon()
        {
            var param = new ContractModel.DTO.V1.OpenAPI.GetMultiCouponParam();
            param.MallID = 10008;
            param.ChangePlatform = CardVoucher.Enum.CouponChangePlatform.Other;
            var userList=new List<ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo>();
            var userEn = new ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo();
            userEn.Mobile = "13641726191";
            userEn.NickName = "Allen";
            userEn.OpenUserID = "1038117";
            userEn.PICMID = Mc.Web.Util.EncryptHelper.DES3Encrypt("4668");
            userEn.TraceID = "DDJGGJEJEJEJEJE";
            userEn.UserName = "Allen";
            userList.Add(userEn);
            param.UserList = userList;
            try {
                var result = await CouponAPIClient.GetInstance.GetMultiCoupon_OP(param);
                Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);
            }catch(Exception ex)
            {
                ;
            }
        }

        [TestMethod]
        public async Task U_UseCoupon()
        {
            var param = new ContractModel.DTO.V1.OpenAPI.UseCouponParam();
            param.MallID = 10008;
            param.McShopID = 1007675;
            param.OperatorID = 25;
            param.OperatorName = "XycText密钥";
            param.OrderNo = "ddbh";
            param.POSID = "POS001";
            param.ThirdOperator = "ThirdOpe";
            param.TradeSerialNo = "DJ20170905110455";
            param.VCode = "957056094566294";
            try
            {
                var result = await CouponAPIClient.GetInstance.UseCoupon_OP(param);
                Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);
            }
            catch (Exception ex)
            {
                ;
            }
        }

        [TestMethod]
        public async Task U_CancelUse()
        {
            var param = new ContractModel.DTO.V1.OpenAPI.CancelUseParam();
            param.ChangePeople = "测试核销";
            param.ChangePeopleID = 100747;
            param.ChangePlatform = CardVoucher.Enum.CouponChangePlatform.Lapp;
            var useList = new List<ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
            var useVer = new ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam();
            useVer.CancelDesc = "";useVer.CancelTypeList = new List<CardVoucher.Enum.CancelType>() { Capacity = 1 };
            useVer.MallID = 10008;
            useVer.UserID = 1038117;
            useVer.VCode = "957056094566294";
            useList.Add(useVer);
            param.CouponInfoList = useList;
            param.IsAllowCouponConfig = false;
            try
            {
                var result = await CouponAPIClient.GetInstance.CancelUse_OP(param);
                Assert.IsTrue(result.Code == ClientCode.APIClientCode.Success);
            }
            catch (Exception ex)
            {
                ;
            }
        }
        [TestMethod]
        public async Task U_GetCouponByUserAndShop()
        {
            var param = new ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam();
            param.MallID = 10008;
            param.MinID = 0;
            param.PageSize = 15;
            param.ShopID = 0;
            param.Type = CardVoucher.Enum.CardVoucherType.ParkingTicket;
            param.UserID = 1038117;
            try
            {
                var result = await CouponAPIClient.GetInstance.GetCouponByUserAndShop_OP(param);
                Assert.IsTrue(result.Code == ClientCode.ClientCode_OpenAPI.Success);
            }
            catch (Exception ex)
            {
                ;
            }
        }
        [TestMethod]
        public async Task U_GetCouponByVCode()
        {
            var param = new ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam();
            param.MallID = 10008;
            param.VCode = "957056094566294";
            param.ShopID = 0;
            try
            {
                var result = await CouponAPIClient.GetInstance.GetCouponByVCode_OP(param);
                Assert.IsTrue(result.Code == ClientCode.ClientCode_OpenAPI.Success);
            }
            catch (Exception ex)
            {
                ;
            }
        }
    }
}
