using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using ShoppingMall.Mobile.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    /// <summary>
    /// 用户相关信息
    /// </summary>
    public class UserController : BaseController
    {
        #region 收货地址
        #region 编辑收货地址
        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "UserAddress_v1")]
        public ActionResult UserAddress_v1(long? id)
        {
            ViewBag.ID = id ?? 0;
            return View();
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "UserAddress")]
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
        public JsonDataResult GetRegionList(bool getProvince = false, int? provinceId = null, int? cityId = null, int? countyId = null)
        {
            var res = UserClient.GetRegionList(true, provinceId, cityId, countyId);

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
            if (countyId.HasValue)
            {
                result.Data = res.Data.TownList.ToList();
            }
            return result;
        }

        #endregion

        #region 收货地址列表
        [CheckLogin(businessSourceID: "3", businessSourceData: "UserAddressList_v1")]
        public ActionResult UserAddressList_v1()
        {
            return View();
        }

        [CheckLogin(businessSourceID: "3", businessSourceData: "UserAddressList")]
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
        [CheckLogin(businessSourceID: "3", businessSourceData: "ShoppingCart")]
        public ActionResult ShoppingCart()
        {
            ViewBag.MallID = MallID;
            return View();
        }
        #endregion
        #endregion

        #region 我的
        /// <summary>
        /// 我的
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "My")]
        public ActionResult My()
        {
            return View();
        }
        #endregion

        #region 兑换

        /// <summary>
        /// 兑换（良币兑换和兑换码）
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "Exchange")]
        public ActionResult Exchange()
        {
            return View();
        }

        /// <summary>
        /// 良币兑换
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "LiangExchange")]
        public ActionResult LiangExchange(long maId)
        {
            return View();
        }

        #endregion
    }
}