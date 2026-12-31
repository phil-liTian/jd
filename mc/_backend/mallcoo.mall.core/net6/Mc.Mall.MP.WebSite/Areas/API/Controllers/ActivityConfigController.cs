using Mc.Mall.MP.WebSite.Areas.API.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mc.Mall.MP.WebSite.Areas.API.Filters;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 优惠核心配置接口
    /// </summary>
    public class ActivityConfigController : ApiController
    {
        public async Task<GetRightsSetHasEditResponse> GetDiscountSet(GetRightsSetRequest request)
        {
            GetRightsSetHasEditResponse res = new GetRightsSetHasEditResponse();
            res.Data = new RightsSetParamModel();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            
            
            return res;
        }
    }
}