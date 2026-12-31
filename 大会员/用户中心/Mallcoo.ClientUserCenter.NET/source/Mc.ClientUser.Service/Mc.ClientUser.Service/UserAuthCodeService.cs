using System;
using System.Threading.Tasks;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Repository;

namespace Mc.ClientUser.Service
{
    public static class UserAuthCodeService
    {
        private static UserAuthCodeRepo _userAuthCodeRepo => RepositoryContainer.Resolve<UserAuthCodeRepo>();

        /// <summary>
        /// 生成授权码
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<ResponseModel<UserAuthCodeCreateResult>> CreateAsync(UserAuthCodeCreateRequest request)
        {
            var response = new ResponseModel<UserAuthCodeCreateResult>();
            if (request.IsInvalid())
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            var model = await _userAuthCodeRepo.CreateAsync(request.MallID, request.Mobile);
            if (string.IsNullOrWhiteSpace(model.AuthCode))
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"授权码生成失败";
                return response;
            }

            response.Data = new UserAuthCodeCreateResult()
            {
                AuthCode = model.AuthCode
            };
            response.Code = CodeEnum.Success.GetValue();
            return response;
        }

        /// <summary>
        /// 使用授权码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> UseAsync(UserAuthCodeUsedRequest request)
        {
            var response = new ResponseModel<string>();
            if (request.IsInvalid())
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            if (!request.IsCheckSign())
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = $"{CodeEnum.ParamsError.GetDesc()}: 验签校验失败";
                return response;
            }

            var userAuthCode = await _userAuthCodeRepo.GetAsync(request.MallID, request.AuthCode);
            if (userAuthCode == null || string.IsNullOrWhiteSpace(userAuthCode.Mobile))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = $"{CodeEnum.ParamsError.GetDesc()}: 授权码不存在";
                return response;
            }

            if (userAuthCode.ExpiredTime < DateTime.Now || userAuthCode.Status != Status.Normal)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = $"{CodeEnum.ParamsError.GetDesc()}: 授权码无效或已过期";
                return response;
            }

            var model = await _userAuthCodeRepo.UsedAsync(request.MallID, request.AuthCode);
            if (string.IsNullOrWhiteSpace(model.AuthCode))
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "授权码使用失败";
                return response;
            }

            response.Data = model.Mobile;
            response.Code = CodeEnum.Success.GetValue();
            return response;
        }
    }
}