using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    public class AuthTokenController : ApiController
    {
        private static AuthTokenService authTokenSer = new AuthTokenService();
        /// <summary>
        /// 根据Code获取用户Token
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns>结果</returns>
        [HttpPost]
        [HttpGet]
        public ResponseModel<string> GetByTicket(string ticket)
        {
            ResponseModel<string> result = new ResponseModel<string>();

            var authToken = authTokenSer.GetByTicket(ticket);
            if (authToken != null)
            {
                result.Data = authToken.Token;
            }
            else
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取用户Token失败";
            }

            return result;
        }

        /// <summary>
        /// 获取用户Token
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<string> GetUserToken(long uid, int siteID)
        {
            ResponseModel<string> result = new ResponseModel<string>();
            var token = authTokenSer.GetUserToken(uid, siteID);
            result.Data = token;
            return result;
        }

        /// <summary>
        /// 获取有效用户Token
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<string> CheckUserToken(long uid)
        {
            var token = authTokenSer.GetUserEffectiveToken(uid);
            if (string.IsNullOrWhiteSpace(token))
            {
                return new ResponseModel<string> { Code = CodeEnum.DataIsNull };
            }
            else
            {
                return new ResponseModel<string> { Code = CodeEnum.Success, Data = token };
            }
        }
    }
}