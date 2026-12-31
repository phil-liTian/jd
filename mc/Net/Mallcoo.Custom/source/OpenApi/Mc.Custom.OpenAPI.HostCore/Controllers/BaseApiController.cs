using Mc.Custom.OpenAPI.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.OpenAPI.HostCore.Controllers
{
    public class BaseApiController : ApiController
    {
        #region 未知异常
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Exception(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = 1;
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }
        #endregion


        public static ResponseModel Error(string msg = "未知错误")
        {
            ResponseModel result = new ResponseModel();
            result.Code = 1;
            result.Message = msg;
            return result;
        }

    }
}
