using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Gift.Entity;

namespace Mc.Gift.ClientApp.API.HostCore.Controllers
{
    public class TestController : BaseApiController
    {

        private static GiftMangerService giftMangerService = new GiftMangerService();

        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        /// <summary>
        /// 修改兑换须知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> UpdateGiftExchangeDesc(GiftOrderDetailRequest request)
        {
            return await giftMangerService.UpdateGiftExchangeDesc(request);
        }


        /// <summary>
        /// 兑换失败，退款库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<long>>> GiftOrderRefundStock(GiftInfoDetailRequest request)
        {
            return await giftMangerService.GiftOrderRefundStock(request);
        }
    }
}
