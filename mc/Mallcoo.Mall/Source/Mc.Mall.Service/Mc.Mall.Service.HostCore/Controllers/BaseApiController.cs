using Mc.Mall.Service.ContractModel;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    public abstract class BaseApiController : ApiController
    {
        #region 未知异常
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = (int)CodeEnum.Error;
            result.Message = ex != null ? ex.Message + ex.StackTrace + (ex.InnerException != null ? ex.InnerException.StackTrace : "") : "未知异常";
            return result;
        }
        #endregion

        /// <summary>
        /// 挂起一会儿(100ms为单位)
        /// </summary>
        public void HangMoment(int num = 5)
        {
            int msUnit = 100;
            DateTime startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < msUnit * num)
            {
                //To do nothing ,just hang there...
            }
        }

    }
}
