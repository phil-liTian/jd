using Mc.Mobile.WebSite.Util.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using ShoppingMall.Mobile.WebSite.Results;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Areas.Lsj.Controllers
{
    /// <summary>
    /// 用户相关信息
    /// </summary>
    public class UserController : WebSite.Controllers.BaseController
    {
        #region 收货地址
        #region 编辑收货地址
        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult UserAddress_v1(long? id)
        {
            ViewBag.ID = id ?? 0;
            return View();
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult UserAddress(long? id)
        {
            ViewBag.ID = id ?? 0;
            return View();
        }

        /// <summary>
        /// 获取省市区
        /// </summary>
        /// <param name="getProvince"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <returns></returns>
        public JsonDataResult GetRegionList(bool getProvince = false, int? provinceId = null, int? cityId = null)
        {
            var res = UserClient.GetRegionList(true, provinceId, cityId);

            var result = new JsonDataResult<List<RegionSModel>>();
            result.Code = (int)res.Code;
            result.Message = res.Message;
            if (getProvince)
            {
                result.Data = res.Data.ProvinceList.ToList();
            }
            if (provinceId.HasValue)
            {
                result.Data = res.Data.CityList.ToList();
            }
            if (cityId.HasValue)
            {
                result.Data = res.Data.CountyList.ToList();
            }
            return result;
        }

        #endregion

        #region 收货地址列表
        [CheckLogin]
        public ActionResult UserAddressList_v1()
        {
            return View();
        }

        [CheckLogin]
        public ActionResult UserAddressList()
        {
            return View();
        }
        #endregion
        #endregion

        #region 购物车
        #region 购物车（视图显示）
        /// <summary>
        /// 购物车（视图显示）
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult ShoppingCart()
        {
            ViewBag.MallID = MallID;
            return View();
        }
        #endregion
        #endregion
    }
}