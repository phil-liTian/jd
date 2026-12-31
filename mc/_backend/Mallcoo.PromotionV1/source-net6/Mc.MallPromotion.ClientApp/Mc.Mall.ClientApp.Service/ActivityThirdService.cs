using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActivityThirdService
    {
        public ActivityThirdService()
        {

        }

        #region 刷新验证码
        /// <summary>
        /// 刷新验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetVCodeResponse> RefreshVCode(GetVCodeRequest request)
        {
            var result = new GetVCodeResponse();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(new Common.Service.ContractModel.GetVCodeRequest()
                {
                    MallID = request.MallID,
                    Type = 2,
                    Scene = Enum.MobileType.ActivitySign
                });
                if (resVC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resVC.Code;
                    result.Message = resVC.Message;
                    return result;
                }
                result.Data = new GetVCodeModel();
                result.Data.ImageKeyword = resVC.Data.Keyword;
                result.Data.CodeImage = resVC.Data.Image;
                return result;
            }
            catch
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "获取验证码失败";
                return result;
            }
        }
        #endregion
    }
}
