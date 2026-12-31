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
    /// 区域
    /// </summary>
    public class RegionController : BaseController
    {
        /// <summary>
        /// 获取根节点所有区域信息 省市区
        /// </summary>
        /// <param name="parentID">根节点</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetByParentID(int parentID, int depth = -1)
        {
            var data = new Dictionary<string, string>();
            data.Add("depth", depth.ToString());
            data.Add("parentID", parentID.ToString());
            var result = CMSAPIClient._client.Get<Result<RegionDomain>>(CMSAPIUrlConfig.Region_Get, data);
            if (result.Code == CodeEnum.Success)
            {
                var region = new List<ShoppingMall.Entity.Region>();
                region.AddRange(result.Data.Shens);
                region.AddRange(result.Data.Shis);
                region.AddRange(result.Data.Qus);
                region.AddRange(result.Data.Towns);
                return Json(new
                {
                    total = region.Count,
                    regionList = region
                });
            }
            else
            {
                throw result.Throw();
            }
        }

        /// <summary>
        /// 获取根节点所有区域信息 省市区
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetByIDs(string ids)
        {
            var data = new Dictionary<string, string>();
            data.Add("ids", ids);
            var result = CMSAPIClient._client.Get<Result<RegionDomain>>(CMSAPIUrlConfig.Region_GetByIDs, data);
            if (result.Code == CodeEnum.Success)
            {
                return Json(new
                {
                    Shen = result.Data.Shens.FirstOrDefault(),
                    Shis = result.Data.Shis,                    
                });
            }
            else
            {
                throw result.Throw();
            }
        }

        [HttpPost]
        public ActionResult GetBySelectForDT(string ids)
        {
            var data = new Dictionary<string, string>();
            data.Add("ids", ids);
            var result = CMSAPIClient._client.Get<Result<RegionDomainDT>>(CMSAPIUrlConfig.Region_GetBySelectForDT, data);
            if (result.Code == CodeEnum.Success)
            {
                return Json(new
                {
                    Shen = result.Data.Shens.FirstOrDefault(),
                    Shis = result.Data.Shis,
                    Qus=result.Data.Qus,
                    SelectProvinceID= result.Data.SelectProvinceID,
                    SelectProvinceName= result.Data.SelectProvinceName,
                    SelectedCityList = result.Data.SelectedCityList
                });
            }
            else
            {
                throw result.Throw();
            }
        }
    }
}