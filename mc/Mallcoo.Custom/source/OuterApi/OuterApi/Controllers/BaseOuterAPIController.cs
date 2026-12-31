using OuterApi.Common;
using OuterApi.Controllers.Interface;
using OuterApi.Filters;
using OuterApi.Models;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class BaseOuterAPIController : BaseApiController, IBaseSignApiController
    {
        public override object ParamError()
        {
            OuterAPIResponseModel result = new OuterAPIResponseModel();
            result.Code = (int)ResponseCode.ParamError;
            result.Message = ResponseCode.ParamError.Description();
            return result;
        }

        public virtual object SignAuthError()
        {
            OuterAPIResponseModel result = new OuterAPIResponseModel();
            result.Code = (int)ResponseCode.SignError;
            result.Message = ResponseCode.SignError.Description();
            return result;
        }

        internal virtual string GetAppSecret(string appId)
        {
            return "";
        }

        //public static OuterAPIResponseModel ParamError()
        //{
        //    OuterAPIResponseModel result = new OuterAPIResponseModel();
        //    result.Code = 0;
        //    result.Message = "参数错误";
        //    return result;
        //}

        //public static OuterAPIResponseModel SignAuthError()
        //{
        //    OuterAPIResponseModel result = new OuterAPIResponseModel();
        //    result.Code = -1;
        //    result.Message = "签名错误";
        //    return result;
        //}

    }
}
