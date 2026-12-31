using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    ///  Mallcoo 产品数据
    /// </summary>
    public class MallcooBrandController : Controller
    {
        /// <summary>
        /// 根据关键字查询 默认取10条
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        //[Obsolete]
        //public ActionResult Search(string key)
        //{
        //    var search = new MallcooBrandSearch();
        //    search.Key = key;
        //    var result = CMSAPIClient._client.Post<MallcooBrandSearch, Result<MallcooBrandDomain>>(CMSAPIUrlConfig.MallcooBrand_Search, search);
        //    List<object> dataList = new List<object>();
        //    foreach (var brand in result.Data.Brands)
        //    {
        //        dataList.Add(new
        //        {
        //            ID = brand.ID,
        //            Name = brand.Name,
        //            Logo = brand.Logo ?? "",
        //            ENName = brand.ENName ?? "",
        //            PinYin = brand.PinYin ?? "",
        //            OtherNames = brand.OtherNames ?? "",
        //            WebSite = brand.WebSite ?? "",
        //            SinaWeibo = brand.SinaWeibo ?? "",
        //            TcWeibo = brand.TcWeibo ?? "",
        //            WeChat = brand.WeChat ?? "",
        //            Desc = brand.Desc ?? ""
        //        });
        //    }
        //    return Json(new { total = dataList.Count, brands = dataList });
        //}
    }
}