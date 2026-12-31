using Mall.Entity;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户接口 mp后台再调用 暂时先不加登录验证
    /// </summary>
    public class MallShopApiController : ApiController
    {
        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<List<MallShopResponse>> GetShopList(MallShopRequest param) {
            var result = new Result<List<MallShopResponse>>();
            try
            {
                var list = MallShopBusiness.GetInstance.GetShops(param);
                result.Data = list;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }
    }
}
