using Mc.AppStore.ClientApp.API.HostCore.Util;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.AppStore.ClientApp.API.HostCore.Controllers
{
    public class BaseApiController : ApiController
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        //[DataMember(Name = "PT")]
        public long ProjectType { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID
        {
            get
            {
                return HttpContextData.GetUID(Request);
            }
        }
        
        /// <summary>
        /// 需要用户登录
        /// </summary>
        /// <returns></returns>
        public static ResponseModel UserTokenError()
        {
            ResponseModel result = new ResponseModel();
            result.Code = Mc.Mall.Code.CodeEnum.UserTokenError.GetValue();
            result.Message = Mc.Mall.Code.CodeEnum.UserTokenError.GetDesc();

            return result;
        }

        #region 未知异常
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = Mc.Mall.Code.CodeEnum.Error.GetValue();
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }
        #endregion

    }
}
