using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// BasicApiController
    /// </summary>
    public class BasicApiController : ApiController
    {
        /// <summary>
        /// DataSource
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public long? ProjectType { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID
        {
            get
            {
                return HttpContextDataHelper.GetUID(Request);
            }
        }

        /// <summary>
        /// 需要用户登录
        /// </summary>
        /// <returns></returns>
        public static ResponseModel UserTokenError()
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.UserTokenError.GetValue();
            result.Message = CodeEnum.UserTokenError.GetDesc();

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
            result.Code = CodeEnum.Error.GetValue();
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }

        /// <summary>
        /// 模型装换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <returns></returns>
        protected ResponseModel<T> ModelConvert<T>(APIResponse<T> response)
        {
            if (response == null)
            {
                return null;
            }

            ResponseModel<T> result = new ResponseModel<T>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = response.Data
            };
            return result;
        }

        #endregion
    }
}