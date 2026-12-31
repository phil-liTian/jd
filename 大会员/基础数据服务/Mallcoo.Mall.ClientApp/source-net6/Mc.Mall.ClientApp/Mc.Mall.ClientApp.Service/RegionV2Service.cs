using MallCoo.Framework.MongoDB;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 省市区
    /// </summary>
    public class RegionV2Service
    {
        private static List<RegionModelV2> regionmodel;

        private readonly RegionV2Repo regionReop;

        public RegionV2Service(RegionV2Repo regionReop)
        {
            this.regionReop = regionReop;
        }

        /// <summary>
        /// 获取省市区列表ByParentID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetRegionListResponse> GetListByParentID(GetRegionRequest request)
        {
            GetRegionListResponse result = new GetRegionListResponse();
            var list = await regionReop.GetListAsync(x => x.ParentID == request.ParentID && x.Status == 1);
            if (list == null)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc();
                return result;
            }
            List<RegionModel> rList = new List<RegionModel>();
            foreach (var item in list)
            {
                rList.Add(ModelConverter.ConvertObject<Region, RegionModel>(item));
            }
            result.Data = rList;
            return result;
        }

        /// <summary>
        /// 获取省市区列表
        /// </summary>
        /// <returns></returns>
        public async Task<GetRegionListV2Response> GetList()
        {
            GetRegionListV2Response result = new GetRegionListV2Response();
            result.Data = new List<RegionModelV2>();
            if (regionmodel != null)
            {
                result.Data = regionmodel;
                return result;
            }

            var list = await regionReop.GetListAsync(filterExp: t => t.Status == 1, sortExp: x => x.ID, sortType: SortType.Ascending);
            if (list == null)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc();
                return result;
            }

            result.Data = new List<RegionModelV2>();
            foreach (var item in list.Where(x => x.ParentID == 0))
            {
                var region = new RegionModelV2() { code = item.ID.ToString(), name = item.Name, sub = new List<RegionModelV2.RegionCity>() };
                foreach (var city in list.Where(x => x.ParentID == item.ID))
                {
                    var regionCity = new RegionModelV2.RegionCity() { code = city.ID.ToString(), name = city.Name, sub = new List<RegionModelV2.RegionDistricts>() };
                    foreach (var districts in list.Where(x => x.ParentID == city.ID))
                    {
                        regionCity.sub.Add(new RegionModelV2.RegionDistricts() { code = districts.ID.ToString(), name = districts.Name });
                    }

                    region.sub.Add(regionCity);
                }
                result.Data.Add(region);
            }
            regionmodel = result.Data;

            return result;
        }


        public async Task<ResponseModel<SearchRegionResponse>> Search(SearchRegionRequest request)
        {
            List<Region> provinces = new List<Region>();
            List<Region> citys = new List<Region>();
            List<Region> distincts = new List<Region>();
            bool searchProvince = false;
            bool searchCity = false;
            bool searchDistinct = false;
            if (!string.IsNullOrWhiteSpace(request.provinceName))
            {
                provinces = await regionReop.SearchRegion(request.provinceName, 1);
                searchProvince = true;
            }
            if (!string.IsNullOrWhiteSpace(request.cityName))
            {
                List<long> parentIds = new List<long>();
                if (provinces != null && provinces.Count > 0)
                {
                    parentIds = provinces.Select(x => x.ID).ToList();
                }
                else if (searchProvince)
                {
                    parentIds.Add(-1);
                }
                citys = await regionReop.SearchRegion(request.cityName, 2, parentIds);
                searchCity = true;
            }
            if (!string.IsNullOrWhiteSpace(request.dintinctName))
            {
                List<long> parentIds = new List<long>();
                if (citys != null && citys.Count > 0)
                {
                    parentIds = citys.Select(x => x.ID).ToList();
                }
                else if (searchCity)
                {
                    parentIds.Add(-1);
                }
                distincts = await regionReop.SearchRegion(request.dintinctName, 3, parentIds);
            }

            var result = new ResponseModel<SearchRegionResponse>();
            result.Data = new SearchRegionResponse();
            Region distinct = new Region();
            if (distincts != null && distincts.Count > 0)
            {
                distinct = distincts[0];
                result.Data.dintinctName = distinct.Name;
                result.Data.dintinctCode = distinct.ID.ToString();
            }
            else
            {
                distinct = null;
            }
            Region city = new Region();
            if (citys != null && citys.Count > 0)
            {
                if (distinct != null)
                {
                    city = citys.FirstOrDefault(x => x.ID == distinct.ParentID);
                }
                else
                {
                    city = citys[0];
                }
                result.Data.cityName = city.Name;
                result.Data.cityCode = city.ID.ToString();
            }
            else { city = null; }
            Region province = new Region();
            if (provinces != null && provinces.Count > 0)
            {
                if (city != null)
                {
                    province = provinces.FirstOrDefault(x => x.ID == city.ParentID);
                }
                else
                {
                    province = provinces[0];
                }
                result.Data.provinceName = province.Name;
                result.Data.provinceCode = province.ID.ToString();
            }
            return result;
        }
    }
}
