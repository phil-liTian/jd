using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raven.Rpc.HttpProtocol;
using Mc.CardVoucher.MP.Service;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.UnitTest
{
    [TestClass]
    public class UnitTest1
    {
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 券信息服务
        /// </summary>
        private static CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public UnitTest1()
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
        }

        [TestMethod]
        public async Task InitPutIn()
        {
            var param = new System.Collections.Generic.List<ContractModel.PutInCoupon>();
            param.Add(new ContractModel.PutInCoupon()
            {
                CardVoucherRuleID = 925,
                EDMaxGet = 555,
                EPMaxGet = 1645,
                IsEDMaxGetInfinite = false,
                IsEPMaxGetInfinite = false,
                MallID = 10008,
                PutInChannelID = 3,
                StoreCount = -1305424328,
                ThirdPartyID = new Guid().ToString("N"),
                ThirdPartyItemID = new Guid().ToString("N"),
                ThirdPartyName = "单元测试",
                Type = Enum.CardVoucherType.Vouchers,
                UpdateID = 1,
                UpdateName = "杨江军单元测试",
            });


            var result = await cviService.InitPutIn(param);



        }

        [TestMethod]
        public async Task GetUserHistoryCoupon()
        {
            //var result1 = await cviService.GetUserHistoryCoupon(10010,200286, Enum.CardVoucherType.None);

            //var result2 = await cviService.GetUserHistoryCoupon(10010, 200286, Enum.CardVoucherType.None,pageSize:10, minID:200286); 
        }
    }
}
