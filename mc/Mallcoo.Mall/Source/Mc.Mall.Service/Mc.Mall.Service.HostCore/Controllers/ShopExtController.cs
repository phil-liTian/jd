using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.Shop;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    /// <summary>
    /// 商家扩展服务
    /// </summary>
    [TracingLog]
    public class ShopExtController : BaseApiController
    {
        private static ShopExtService shopExtService = new ShopExtService();

        #region 获取商户中包含哪些团购信息


        /// <summary>
        /// 获取商户中包含哪些团购信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<long>>> GetShopGrouponIDList(GetShopGrouponIDListRequest request)
        {
            return await shopExtService.GetShopGrouponIDList(request);
        }
        #endregion

    }
}
