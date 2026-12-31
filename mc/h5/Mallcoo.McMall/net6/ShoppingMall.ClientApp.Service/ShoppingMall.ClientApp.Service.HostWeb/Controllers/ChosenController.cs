using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 精选商品
    /// </summary>
    [Route("[controller]/[action]")]
    public class ChosenController : BaseApiController
    {
        private ChosenService chosenService;

        public ChosenController()
        {
            chosenService = new ChosenService();
        }

        /// <summary>
        /// 首页 精选商品
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ChosenList> GetList(long? cid = 0)
        {
            return chosenService.GetList(MallID, cid);
        }

        /// <summary>
        /// 精选分类的更多（精选分类列表）
        /// </summary>
        /// <param name="platform">请求平台 0|默认 24|抖音</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<CustomerCategoryChosenItemSModel>> GetCategoryList([FromQuery]DeliveryChannelType platform=0)
        {
            return chosenService.GetChosenCategoryList(MallID, platform);
        }



        /// <summary>
        /// 页面管理组件 接口 获取指定聚合分类下的商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ChosenModel> GetChosenProducts(GetChosenProductsRequest request) {
            return chosenService.GetChosenProducts(request);
        }

    }
}