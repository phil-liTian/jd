using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.ClientApp.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Service.General
{
    /// <summary>
    /// 验证码 service
    /// </summary>
    public class VCodeService
    {
        #region 初始化

        #endregion

        #region 获取一个验证码
        /// <summary>
        /// 获取一个图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetVCodeModel>> GetVCode(GetVCodeRequest request)
        {
            ResponseModel<GetVCodeModel> response = new ResponseModel<GetVCodeModel>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            #endregion

            var getVCodeRequest = new Common.Service.ContractModel.GetVCodeRequest()
            {
                Height = request.Height,
                Width = request.Width,
                MallID = request.MallID,
                Type = request.Type,
                Scene = (Mall.Enum.MobileType)request.MobileType,
                Header = request.Header
            };
            var getVCodeResponse = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(getVCodeRequest);
            if (getVCodeResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = getVCodeResponse.Code;
                response.Message = getVCodeResponse.Message;
                return response;
            }

            #region 拼接结果集
            response.Data = new GetVCodeModel()
            {
                Image = getVCodeResponse.Data.Image,
                Keyword = getVCodeResponse.Data.Keyword
            };
            #endregion

            return response;
        }
        #endregion

        #region 验证验证码
        /// <summary>
        /// 验证验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CheckVCode(CheckVCodeRequest request)
        {
            ResponseModel response = new ResponseModel();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.VCode) || string.IsNullOrWhiteSpace(request.Keyword))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            #endregion

            var checkVCodeRequest = new Common.Service.ContractModel.CheckVCodeRequest()
            {
                MallID = request.MallID,
                Scene = (Mall.Enum.MobileType)request.MobileType,
                Type = request.Type,
                Keyword = request.Keyword,
                VCode = request.VCode
            };
            var checkVCodeResponse = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(checkVCodeRequest);

            response.Code = checkVCodeResponse.Code;
            response.Message = checkVCodeResponse.Message;

            return response;
        }
        #endregion
    }
}
