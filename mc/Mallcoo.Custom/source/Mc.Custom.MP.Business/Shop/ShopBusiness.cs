using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Shop
{
    /// <summary>
    /// 商户信息处理
    /// </summary>
    public static class ShopBusiness
    {
        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<GetShopListResponse> GetListAsync(long mallId)
        {
            var shopsRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest()
            {
                MallID = mallId,
                IsGetPromtion = false
            });
            return shopsRes;
        }
    }
}
