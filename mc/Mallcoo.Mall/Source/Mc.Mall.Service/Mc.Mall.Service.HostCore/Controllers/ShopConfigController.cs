using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class ShopConfigController : BaseApiController
    {
        #region 批量获取商户对应的商户配置信息
        /// <summary>
        /// 批量获取商户对应的商户配置信息
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<GetShopConfigModel>>> GetShopConfigList(GetShopConfigRequest request)
        {
            return await ShopConfigService.GetInstance.GetShopConfigList(request);
        }
        #endregion

    }
}
