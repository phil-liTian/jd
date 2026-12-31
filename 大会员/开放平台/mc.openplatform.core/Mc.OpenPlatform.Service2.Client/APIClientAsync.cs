using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Model;
using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Param;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service2.Client
{
    /// <summary>
    /// 枚举扩展
    /// </summary>
    public partial class APIClient
    {
        /// <summary>
        /// 读取接口配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ApiConfigInvokeResponse> ApiConfigInvokeAsync(ApiConfigInvokeParam request)
        {
            var res = await _client.PostAsync<ApiConfigInvokeParam, ApiConfigInvokeResponse>(APIUrl.ApiConfigInvoke, request);

            return res;
        }

    }
}
