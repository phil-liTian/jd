using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingMall.ContractModel;
using ShoppingMall.Service.Express;
using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.Service.Kuaidi100;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum.Express;

namespace Shopping.Service.Test.Express
{
    [TestClass]
    public class ExpressUnitTest
    {
        [TestMethod]
        public void GetExpressCompony()
        {
            var res = ExpressService.GetInstance.GetExpressCompany();
        }

        [TestMethod]
        public void GetExpressFollows()
        {
            var req = new ExpressFollowRequest
            {
                ExpressCompanyCode = "yuantong",
                ExpressNumber = "200093247451",
                SourceType = SourceType.Lottery
            };

            var res = ExpressService.GetInstance.GetExpressFollows(req);
        }



        [TestMethod]
        public void SaveExoress()
        {
            ExpressService.GetInstance.SaveExpresses(new ShoppingMall.ContractModel.ShoppingService.ExpressRequest.ExpressRequest
            {
                MallID = 10296,
                SourceType = SourceType.Shopping,
                UID = 1111,
                UserName = "test",
                Expresses = new List<ShoppingMall.ContractModel.ShoppingService.ExpressRequest.ExpressInfo>() {
                new ShoppingMall.ContractModel.ShoppingService.ExpressRequest.ExpressInfo{
                ExpressCompanyCode="shunfeng",
                ExpressNumber="SF1030101513665",
                Phone="15021751718"
                }
                }

            });
        }
    }
}
