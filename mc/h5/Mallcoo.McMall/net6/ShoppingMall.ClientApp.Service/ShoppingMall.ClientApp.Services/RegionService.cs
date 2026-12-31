using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 城市区域
    /// </summary>
    public class RegionService : IBaseService
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="getProvince"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <returns></returns>
        public RegionResponse GetList(bool getProvince = false, int? provinceId = null, int? cityId = null, int? countyId = null)
        {
            List<ShoppingMall.Entity.Region> provlist = null;
            List<ShoppingMall.Entity.Region> citylist = null;
            List<ShoppingMall.Entity.Region> countylist = null;
            List<ShoppingMall.Entity.Region> townList = null;
            if (getProvince)
            {
                provlist = RegionBusiness.GetInstance.GetRegionList(0);
            }

            if (provinceId.HasValue)
            {
                citylist = RegionBusiness.GetInstance.GetRegionList(provinceId.Value);
            }

            if (cityId.HasValue)
            {
                countylist = RegionBusiness.GetInstance.GetRegionList(cityId.Value);
            }
            if (countyId.HasValue)
            {
                townList = RegionBusiness.GetInstance.GetRegionList(countyId.Value);
            }

            var data = new RegionResponse();
            data.ProvinceList = provlist != null ? provlist.Select(x => ModelConverter.ConvertObject<Region, RegionSModel>(x)) : null;
            data.CityList = citylist != null ? citylist.Select(x => ModelConverter.ConvertObject<Region, RegionSModel>(x)) : null;
            data.CountyList = countylist != null ? countylist.Select(x => ModelConverter.ConvertObject<Region, RegionSModel>(x)) : null;
            data.TownList = townList != null ? townList.Select(x => ModelConverter.ConvertObject<Region, RegionSModel>(x)) : null;

            return data;
        }

        /// <summary>
        /// 获取子级地址
        /// </summary>
        /// <param name="parentID"></param>
        /// <param name="type">0 全部 1 过滤港澳台以及海外</param>
        /// <returns></returns>
        public RegionChildrenResponse GetChildren(int parentID, int type)
        {
            List<ShoppingMall.Entity.Region> regionlist = null;

            regionlist = RegionBusiness.GetInstance.GetRegionList(parentID, type);

            var data = new RegionChildrenResponse()
            {
                ChildList = regionlist != null ? regionlist.Select(x => ModelConverter.ConvertObject<Region, RegionSModel>(x)) : null,
            };

            return data;
        }

        /// <summary>
        /// 根据名称获取地址信息
        /// </summary>
        /// <param name="provinceName"></param>
        /// <param name="cityName"></param>
        /// <param name="countyName"></param>
        /// <param name="townName"></param>
        /// <returns></returns>
        public RegionNameMappingResponse GetListByNames(string provinceName, string cityName, string countyName, string townName)
        {
            RegionNameMappingResponse response = new RegionNameMappingResponse();

            Region prov = null;
            Region city = null;
            Region county = null;
            Region town = null;

            prov = RegionBusiness.GetInstance.GetByName(provinceName, 0, 1);
            if (prov == null)
            {
                return response;
            }
            response.Province = ModelConverter.ConvertObject<Region, RegionSModel>(prov);

            city = RegionBusiness.GetInstance.GetByName(cityName, prov.ID, 2);
            if (city == null)
            {
                return response;
            }
            response.City = ModelConverter.ConvertObject<Region, RegionSModel>(city);

            county = RegionBusiness.GetInstance.GetByName(countyName, city.ID, 3);
            if (county == null)
            {
                return response;
            }
            response.County = ModelConverter.ConvertObject<Region, RegionSModel>(county);

            ///四级地址可能不存在
            town = RegionBusiness.GetInstance.GetByName(countyName, county.ID, 4);
            var allTowns = RegionBusiness.GetInstance.GetRegionList(county.ID);
            response.Town = ModelConverter.ConvertObject<Region, RegionSModel>(town);
            if (town == null && allTowns.Count > 0)
            {
                return response;
            }

            response.IsDeepest = true;
            return response;
        }


        /// <summary>
        /// 直辖市
        /// </summary>
        private int[] SepcCity = new int[] { 110100, 120100, 310100, 500100 };

        /// <summary>
        /// 按照首字母排序
        /// </summary>
        /// <returns></returns>
        public ResponseModel<List<RegionInitialDto>> GetRegionForInitial()
        {
            var result = new ResponseModel<List<RegionInitialDto>>();
            var regions = RegionBusiness.GetInstance.GetRegions(2, SepcCity).OrderBy(x => x.Initial).ToList();
            var list = (from a in regions.Where(x => x.Depth == 1)
                        join b in regions.Where(x => x.Depth == 2) on a.ID equals b.ParentID
                        join c in regions.Where(x => x.Depth == 3) on b.ID equals c.ParentID into d
                        from e in d.DefaultIfEmpty()
                        select new
                        {
                            Initial = e == null ? b.Initial : e.Initial,
                            Prce = a.Name,
                            PrceId = a.ID,
                            City = b.Name,
                            CityId = b.ID,
                            Area = e?.Name,
                            AreaId = e?.ID ?? 0
                        }).OrderBy(x => x.Initial).ThenBy(x => x.AreaId).ThenBy(x=>x.CityId).ToList();
            var query = (from a in list
                         group a by a.Initial into gp
                         select new RegionInitialDto
                         {
                             Initial = gp.Key,
                             Regions = gp.Select(x => new RegionDto
                             {
                                 Prce = x.Prce,
                                 PrceId = x.PrceId,
                                 City = x.City,
                                 CityId = x.CityId,
                                 Area = x.Area,
                                 AreaId = x.AreaId
                             }).ToList()
                         }).ToList();

            result.Data = query;
            return result;
        }

        /// <summary>
        /// 搜索省市区
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<RegionDto>> Search(RegionSearchRequest request)
        {
            var result = new ResponseModel<List<RegionDto>>();
            result.Data = new List<RegionDto>();
            if (string.IsNullOrEmpty(request.Keyword)) {
                return result;
            }
            var searchList = RegionBusiness.GetInstance.Search(3, request.Keyword);
            if (searchList.Count == 0)
            {
                return result;
            }
            var allRegions = RegionBusiness.GetInstance.GetListByDepth(3);
            foreach (var item in searchList)
            {
                if (result.Data.Count >= 20) {
                    break;    
                }
                if (item.Depth == 1)
                {
                    var citys = allRegions.Where(x => x.ParentID == item.ID&&x.Depth==2).OrderBy(x=>x.ID).ToList();
                    foreach (var it in citys)
                    {
                        if (result.Data.Count >= 20)
                        {
                            break;
                        }
                        result.Data.Add(new RegionDto
                        {
                            Prce = item.Name,
                            PrceId = item.ID,
                            City=it.Name,
                            CityId=it.ID
                        });
                    }
                }
                else if (item.Depth == 2)
                {
                    var prce = allRegions.FirstOrDefault(x=>x.ID==item.ParentID);
                    result.Data.Add(new RegionDto
                    {
                        Prce = prce.Name,
                        PrceId = prce.ID,
                        City = item.Name,
                        CityId = item.ID
                    });
                }
                else if (item.Depth == 3) {
                    var city = allRegions.FirstOrDefault(x => x.ID == item.ParentID);
                    var prce = allRegions.FirstOrDefault(x => x.ID == city.ParentID);//todo
                    result.Data.Add(new RegionDto
                    {
                        Prce = prce.Name,
                        PrceId = prce.ID,
                        City = city.Name,
                        CityId = city.ID,
                        Area=item.Name,
                        AreaId=item.ID
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// 定位根据经纬度获取省市区信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<RegionDto> GetLocation(GetLocationRequest request) {
            var result = new ResponseModel<RegionDto>();
            var data = RegionBusiness.GetInstance.GetLocation(request);
            if (data == null) {
                result.Code = Code.CodeEnum.Error;
                result.Message = "获取省市区失败";
                return result;
            }
            result.Data = data;
            return result;
        }
    }
}
