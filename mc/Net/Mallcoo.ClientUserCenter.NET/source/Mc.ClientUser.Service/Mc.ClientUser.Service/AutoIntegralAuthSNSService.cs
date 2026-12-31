using System.Threading.Tasks;
using Mc.ClientUser.Entity.SNS;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;

namespace Mc.ClientUser.Service
{
    public class AutoIntegralAuthSNSService : IAutoIntegralAuthSNSService
    {
        private readonly IAutoIntegralAuthSNSRepo _autoIntegralAuthSnsRepo;

        public AutoIntegralAuthSNSService(IAutoIntegralAuthSNSRepo autoIntegralAuthSnsRepo = null)
        {
            _autoIntegralAuthSnsRepo = autoIntegralAuthSnsRepo ?? RepositoryContainer.Resolve<AutoIntegralAuthSNSRepo>();
        }

        public async Task<ResponseModel> CreateAsync(AutoIntegralAuthSNSCreateRequest request)
        {
            var result = new ResponseModel
            {
                Message = string.Empty
            };
            if (request == null || request.IsInvalid())
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var exists = await _autoIntegralAuthSnsRepo.ExistsAsync(request.MallID, request.AppID, request.OpenID, request.SNSType);
            if (exists)
            {
                return result;
            }

            var entity = new AutoIntegralAuthSNS
            {
                MallID = request.MallID,
                UserID = request.UserID,
                OpenID = request.OpenID,
                AppID = request.AppID,
                SNSType = request.SNSType
            };
            await _autoIntegralAuthSnsRepo.CreateAsync(entity);

            return result;
        }

        public async Task<ResponseModel<bool>> ExistsAsync(AutoIntegralAuthSNSExistsRequest request)
        {
            var result = new ResponseModel<bool>
            {
                Message = string.Empty
            };
            if (request == null || request.IsInvalid())
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            
            result.Data = await _autoIntegralAuthSnsRepo.ExistsAsync(request.MallID, request.AppID, request.OpenID, request.SNSType);

            return result;
        }
    }
}