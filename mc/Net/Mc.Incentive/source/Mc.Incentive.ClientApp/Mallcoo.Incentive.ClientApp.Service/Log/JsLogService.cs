using System;
using System.Threading.Tasks;
using Mc.Incentive.ClientApp.Code;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Log;
using Mc.Incentive.ClientApp.Repository.Log;
using Mc.Incentive.Entity.Log;
using Mallcoo.Incentive.ClientApp.Repository;

namespace Mc.Incentive.ClientApp.Service.Log
{
    /// <summary>
    /// 前端JS 错误日志
    /// </summary>
    public class JsLogService
    {
        #region 仓储实例化
        /// <summary>
        /// 订单日志-异步仓储
        /// </summary>
        private static JsLogRepositoryAsync jsLogRepAsync
        {
            get { return RepositoryContainer.Resolve<JsLogRepositoryAsync>(); }
        }
        #endregion

        #region GetInstance
        private static readonly Lazy<JsLogService> _lazy = new Lazy<JsLogService>(() => { return new JsLogService(); });
        public static JsLogService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private JsLogService() { }
        #endregion

        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LappResponse> Save(SaveParam request)
        {
            LappResponse response = new LappResponse();
            if(string.IsNullOrEmpty(request.Msg) && string.IsNullOrEmpty(request.Url))
            {
                response.Code = Code.ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            JsLog entity = new JsLog()
            {
                ColumnNumber = request.ColumnNumber,
                LineNumber = request.LineNumber,
                MallID = request.MallID,
                Msg = request.Msg,
                Url = request.Url
            };
            await jsLogRepAsync.Add(entity);
            return response;
        }
    }
}
