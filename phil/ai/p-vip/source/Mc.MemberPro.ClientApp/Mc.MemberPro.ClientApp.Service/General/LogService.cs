using Mc.MemberPro.ClientApp.Repository;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.ClientApp.General;
using Mc.MemberPro.Entity.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Service.General
{
    /// <summary>
    /// 日志 service
    /// </summary>
    public class LogService
    {
        #region 初始化
        /// <summary>
        /// Js日志 - 异步仓储
        /// </summary>
        private readonly JsLogRepositoryAsync JsLogRepAsync;

        public LogService(JsLogRepositoryAsync jsLogRepositoryAsync)
        {
            this.JsLogRepAsync = jsLogRepositoryAsync;
        }
        #endregion

        #region 上传js日志
        /// <summary>
        /// 上传js日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> JsLogAdd(JsLogAddRequest request)
        {
            ResponseModel response = new ResponseModel();

            #region 参数校验
            if(request == null || string.IsNullOrWhiteSpace(request.Msg) || string.IsNullOrWhiteSpace(request.Url))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            #endregion

            JsLog entity = new JsLog()
            {
                ColumnNumber = request.ColumnNumber,
                LineNumber = request.LineNumber,
                MallID = request.MallID,
                Msg = request.Msg,
                Url = request.Url
            };
            await JsLogRepAsync.Add(entity);
            return response;
        }
        #endregion
    }
}
