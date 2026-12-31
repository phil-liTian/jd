using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ShopController : BaseApiController
    {
        #region 业务
        private readonly ShopService shopService;
        public ShopController(ShopService shopService)
        {
            this.shopService = shopService;
        }
        #endregion

        #region 商户详情该商户所属的优惠和团购信息
        /// <summary>
        /// 商户详情该商户所属的优惠和团购信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PGResponse> GetPG_ByShop(GetShopRequest shopRequest)
        {
            return await shopService.GetPG_ByShop(shopRequest);
        }
        #endregion
    }
}
