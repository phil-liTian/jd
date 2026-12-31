using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mc.Content.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.ClientApp.Service.ContractModel;

namespace Mc.Content.ClientApp.Service.Tests
{
    [TestClass()]
    public class GiftMangerServiceTests
    {
        [TestMethod()]
        public async Task GetGiftCategoryListTest()
        {
            GiftMangerService GiftMangerService = new GiftMangerService();
            //var result = await GiftMangerService.GetGiftCategoryList(new GiftCategoryRequest { MallID = 10007, PageIndex = 1, PageSize = 10 });
            var result2 = await GiftMangerService.GetGiftInfoList(new GiftInfoListRequest { MallID = 10007, PageIndex=1,PageSize=10});
            var result3 = await GiftMangerService.GetGiftInfoDetail(new GiftInfoDetailRequest { MallID =1,GID = 5 });
        }

    }
}