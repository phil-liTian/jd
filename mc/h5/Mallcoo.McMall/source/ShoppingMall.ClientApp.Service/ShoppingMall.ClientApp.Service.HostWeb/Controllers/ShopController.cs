using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    public class ShopController : BaseApiController
    {
        private ShopService shopService;

        public ShopController()
        {
            shopService = new ShopService();
        }

        /// <summary>
        /// 获取该商场下所有可用的商户列表
        /// </summary>
        /// <param name="lon">用户当前所处位置的经度</param>
        /// <param name="lat">用户当前所处位置的纬度</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ShopResponse> GetShopList(double lon = 0, double lat = 0)
        {
            return shopService.GetShopListByMid(MallID, lon, lat);
        }

        /// <summary>
        /// 获取该商场下默认的一个商户实体（ShopID升序排列，取第一个）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ShopSModel> GetShopDefault(double lon = 0, double lat = 0)
        {
            ResponseModel<ShopSModel> response = new ResponseModel<ShopSModel>();
            //return shopService.GetShopDefaultByMid(MallID);
            var ret = shopService.GetShopListByMid(MallID, lon, lat);
            if (ret.Data != null && ret.Data.SohpSModelList != null && ret.Data.SohpSModelList.Count > 0)
            {
                response.Data = ret.Data.SohpSModelList[0];
            }
            return response;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ShopSModel> GetShop(long sid)
        {
            return shopService.GetShop(sid);
        }

        /// <summary>
        /// 获取商户名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<string> GetShopName(long sid)
        {
            return shopService.GetShopName(sid);
        }

        /// <summary>
        /// 获取商户别名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<string> GetSecondaryName(long sid)
        {
            return shopService.GetSecondaryName(sid);
        }

        //#region 获取展示在首页的商户模块接口
        ///// <summary>
        ///// 获取展示在首页的商户模块接口
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //public ResponseModel<GetShowShopCareModel> GetShowShopCare()
        //{
        //    return shopService.GetShowShopCare(MallID);
        //}
        //#endregion

        #region 获取积分商城商户列表，支持分页
        /// <summary>
        /// 获取积分商城商户列表，支持分页
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pi">当前页码</param>
        /// <param name="ps">每页展示条数</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetShowShopCareModel> GetShowShopList(string shopName = "", int pi = 1, int ps = 10)
        {
            return shopService.GetShowShopList(MallID, shopName, pi, ps);
        }
        #endregion
    }
}
