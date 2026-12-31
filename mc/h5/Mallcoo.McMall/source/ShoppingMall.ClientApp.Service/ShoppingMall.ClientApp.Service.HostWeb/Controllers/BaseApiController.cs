using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseApiController : ApiController
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        //private long? uid;

        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public long? ProjectType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BaseApiController()
            : base()
        {
        }

        /// <summary>
        /// 获取用户UID
        /// </summary>
        /// <returns></returns>
        //public long GetUID()
        //{
        //    if (uid.HasValue)
        //    {
        //        return uid.Value;
        //    }

        //    if (!string.IsNullOrEmpty(Token))
        //    {
        //        var result = Business.UserTokenBusiness.GetInstance.Verify(Token, MallID);
        //        if (result.Code == CodeEnum.Success && result.Data)
        //        {
        //            uid = result.Data2;
        //        }
        //    }

        //    if (uid.HasValue)
        //    {
        //        return uid.Value;
        //    }

        //    throw new MustLoginException();
        //}

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID
        {
            get
            {
                return HttpContentData.GetUID(Request);
            }
        }


        /// <summary>
        /// 需要用户登录
        /// </summary>
        /// <returns></returns>
        public static ResponseModel MustLogin()
        {
            ResponseModel result = new ResponseModel();
            result.Code = (CodeEnum)Mc.Mall.Code.CodeEnum.UserTokenError;
            result.Message = "用户未登录或身份失效";

            return result;
        }

        #region 错误提示
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.Error;
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }
        /// <summary>
        /// 报错
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(string err)
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.Error;
            result.Message = err;
            return result;
        }
        #endregion
        
    }
}
