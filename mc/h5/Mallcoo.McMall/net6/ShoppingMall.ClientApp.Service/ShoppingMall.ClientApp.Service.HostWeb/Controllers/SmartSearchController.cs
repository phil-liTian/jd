using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 搜索
    /// </summary>
    [Route("[controller]/[action]")]
    public class SmartSearchController : BaseApiController
    {
        private SmartSearchService smartSearchService;
        public SmartSearchController()
        {
            smartSearchService = new SmartSearchService();
        }

        /// <summary>
        /// 智能搜索
        /// </summary>
        /// <param name="categoryId"></param>
        /// <param name="typeId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="pNameLike"></param>
        /// <param name="iCan"></param>
        /// <param name="myBonus"></param>
        /// <param name="miniIndex"></param>
        /// <param name="sourceType">来源 0 默认 1 餐饮</param>       
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<SmartSearchResponse> SmartSearch(long? categoryId, int typeId = 1, int pi = 1, int ps = 10, string pNameLike = null, bool iCan = false, decimal myBonus = 0, bool miniIndex = false, DeliveryChannelType platform=0, int sourceType = 0)
        {
            ResponseModel<SmartSearchResponse> response = new ResponseModel<SmartSearchResponse>();

            int page = 0;
            var data= smartSearchService.SmartSearch(MallID, out page, categoryId, typeId, pi, ps, pNameLike, iCan, myBonus, ShopID, miniIndex, platform, sourceType: sourceType);
            response.Data = data;
            response.Data.page = page;

            return response;
        }
    }
}