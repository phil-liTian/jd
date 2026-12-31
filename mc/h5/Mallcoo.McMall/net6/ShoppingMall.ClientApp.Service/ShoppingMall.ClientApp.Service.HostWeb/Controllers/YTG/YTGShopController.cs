using System.Collections.Generic;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.YTG;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.YTG.Request;
using ShoppingMall.ClientApp.ServiceModel.YTG.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.YTG
{
    /// <summary>
    /// 颐堤港定制 商户相关
    /// </summary>
    [Route("")]
    public class YTGShopController : BaseApiController
    {

        /// <summary>
        /// 根据商户ID集合获取商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ytg/shop/list")]
        public ResponseModel<List<YtgGetShopListModel>> GetList(YtgGetShopListRequest request)
        {
            return YtgShoppingService.GetInstance.GetList(request);
        }
    }
}
