using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.Service
{
    public interface IAutoIntegralAuthSNSService
    {
        Task<ResponseModel> CreateAsync(AutoIntegralAuthSNSCreateRequest request);
        Task<ResponseModel<bool>> ExistsAsync(AutoIntegralAuthSNSExistsRequest request);
    }
}