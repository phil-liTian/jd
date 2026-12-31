using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.ContractModel.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.Client
{
    /// <summary>
    /// 获取banner的配置
    /// </summary>
    public partial class CatCouponAPIClient
    {
        /// <summary>
        /// 获取banner的配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<BannerConfigResponse>> GetBannerConfigAsync(GetBannerConfigRequest request)
        {
            return await _client.PostAsync<GetBannerConfigRequest, APIResponse<BannerConfigResponse>>(APIUrl.GetBannerConfig, request);
        }
    }
}
