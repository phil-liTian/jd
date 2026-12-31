using OuterApi.Exceptions;
using OuterApi.Filters;
using OuterApi.Models;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using OuterApi.Common;

namespace OuterApi.Controllers
{
    public interface IBaseAuthAPIController<TRequest, TResponse>
    //where TRequest : Models.RequestModel
    //where TResponse : ResponseModel
    {
        TResponse SignAuthError();
        TResponse ParamError();
    }
    public class BaseAuthAPIController<TRequest, TResponse, TApp> : ApiController, IBaseAuthAPIController<TRequest, TResponse>
         where TRequest : Models.RequestModel
        where TResponse : ResponseModel, new()
        where TApp : class, new()
    {
        public virtual TResponse ParamError()
        {
            TResponse result = new TResponse();
            result.Code = (int)Common.ResponseCode.ParamError;
            result.Message = Common.ResponseCode.ParamError.Description();
            return result;
        }

        public virtual TResponse SignAuthError()
        {
            TResponse result = new TResponse();
            result.Code = (int)Common.ResponseCode.SignError;
            result.Message = Common.ResponseCode.SignError.Description();
            return result;
        }

        internal virtual TApp GetApp(object inParam)
        {
            throw new NotConfiguredException();
        }


    }
}
