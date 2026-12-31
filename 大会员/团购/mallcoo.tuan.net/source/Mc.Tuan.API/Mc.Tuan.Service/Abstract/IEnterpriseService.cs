using Mc.Tuan.API.ContractModel;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    public interface IEnterpriseService
    {
        /// <summary>
        /// 创建订单
        /// </summary>
        /// <returns></returns>
        Task<ResponseModel<QueryEnterpriseConfigResponse>> QueryEnterpriseConfig(QueryEnterpriseConfigRequest request);
    }
}
