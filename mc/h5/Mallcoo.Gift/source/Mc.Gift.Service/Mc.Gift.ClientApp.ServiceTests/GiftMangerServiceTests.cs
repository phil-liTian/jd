using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mc.Gift.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Mobile.WebSite.Util;

namespace Mc.Gift.ClientApp.Service.Tests
{
    [TestClass()]
    public class GiftMangerServiceTests
    {
        [TestMethod()]
        public async Task GetGiftCategoryListTest()
        {


            var startTime = DateTime.Now.Date;// 00:00:00
            var endTime = startTime.AddDays(1);// 23:59:59
            int weekNow = Convert.ToInt32(startTime.DayOfWeek);//从周日始至周六止[0-6]) 
            startTime = startTime.AddDays(1 - weekNow);
            endTime = startTime.AddDays(6);
            startTime = startTime.AddDays(1 - startTime.Day);
            endTime = startTime.AddMonths(1).AddDays(-1);

            //GiftMangerService GiftMangerService = new GiftMangerService();
            ////var result = await GiftMangerService.GetGiftCategoryList(new GiftCategoryRequest { MallID = 10007, PageIndex = 1, PageSize = 10 });
            ////var result2 = await GiftMangerService.GetGiftInfoList(new GiftInfoListRequest { MallID = 10007, PageIndex=1,PageSize=10});
            ////var result3 = await GiftMangerService.GetGiftInfoDetail(new GiftInfoDetailRequest { MallID =1,GID = 5 });
            //var result = await GiftMangerService.ExchangeGift(new ExchangeRequest {
            //    Count =1,
            //    GID = 83,
            //    MallID = 10010,
            //    UID = 1004817,
            //});
        }


        /// <summary>
        /// 礼品接口调用测试
        /// </summary>
        /// <returns></returns>
        [TestMethod()]
        public async Task GetGiftInfosByGiftInfoIdLstTest() 
        {
            var idlist = new List<long> { 85,87,91 };
            GiftInfoListByGiftInfoIdLstRequest request = new GiftInfoListByGiftInfoIdLstRequest()
            {
                MallID = 10010,
                GiftInfoIdLst = idlist
            };
            Gift.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat("https://m-t.mallcoo.cn/api/gift/"))));
            var list =await Gift.Client.APIClient.GetInstance.GetGiftInfosByGiftInfoIdLst(request);
        }

        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        [TestMethod()]
        public async Task DemoTest()
        {
            decimal d = decimal.Parse(string.Format("{0:F}", 45.123456));
            string res = double.Parse(string.Format("{0:N}", d)).ToString();
        }
    }
}