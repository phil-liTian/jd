using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 精选商品
    /// </summary>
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
        [System.Web.Http.HttpPost]
        public ResponseModel<ChosenList> GetList(long? cid = 0)
        {
            return chosenService.GetList(MallID, cid);
        }

        /// <summary>
        /// 精选分类的更多（精选分类列表）
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public ResponseModel<List<CustomerCategoryChosenItemSModel>> GetCategoryList()
        {
            return chosenService.GetChosenCategoryList(MallID);
        }



        /// <summary>
        /// 页面管理组件 接口 获取指定聚合分类下的商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public ResponseModel<ChosenModel> GetChosenProducts(GetChosenProductsRequest request) {
            return chosenService.GetChosenProducts(request);
        }

    }
}