using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 城市区域
    /// </summary>
    [Route("[controller]/[action]")]
    public class RegionController : BaseApiController
    {
        private RegionService regionService;

        /// <summary>
        /// 
        /// </summary>
        public RegionController()
        {
            regionService = new RegionService();
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="getProvince"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<RegionResponse> GetList(bool getProvince = false, int? provinceId = null, int? cityId = null, int? countyId = null)
        {
            var data = regionService.GetList(getProvince, provinceId, cityId, countyId);
            ResponseModel<RegionResponse> result = new ResponseModel<RegionResponse>(data);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="parentID"></param>
        /// <param name="type">0 全部 1 过滤港澳台以及海外</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<RegionChildrenResponse> GetChildren(int parentID=0,int type=0)
        {
            var data = regionService.GetChildren(parentID,type);
            ResponseModel<RegionChildrenResponse> result = new ResponseModel<RegionChildrenResponse>(data);

            return result;
        }

        [HttpPost]
        public ResponseModel<RegionNameMappingResponse> GetListByNames(string provinceName=null, string cityName=null, string countyName=null, string townName=null)
        {
            var data = regionService.GetListByNames(provinceName, cityName, countyName, townName);
            ResponseModel<RegionNameMappingResponse> result = new ResponseModel<RegionNameMappingResponse>(data);

            return result;
        }

        /// <summary>
        /// 按照首字母 查找全部市级
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<RegionInitialDto>> GetListByInitial() {
            return regionService.GetRegionForInitial();
        }

        /// <summary>
        /// 省市区模糊搜索
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<RegionDto>> Search(RegionSearchRequest request) {
            return regionService.Search(request);
        }


        /// <summary>
        /// 定位根据经纬度获取省市区信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<RegionDto> GetLocation(GetLocationRequest request) {
            return regionService.GetLocation(request);
        }
    }
}
