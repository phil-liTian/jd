using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WuYue.WeChat.API.Filter;

namespace WuYue.WeChat.API.Controllers
{
    [ConfigAttribute]
    [CheckLogin]
    public class BaseAPIController : ApiController
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// cms后台账户
        /// </summary>
        public CMSUserSModel CMSUser { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BaseAPIController()
            : base()
        {
        }

        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = 0;
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }
    }
}
