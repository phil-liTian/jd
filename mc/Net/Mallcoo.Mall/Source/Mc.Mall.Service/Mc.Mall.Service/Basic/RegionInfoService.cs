using Mc.Mall.Entity;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 省市县区域数据查询
    /// </summary>
    public class RegionInfoService
    {
        #region 仓储
        /// <summary>
        /// 省市县仓储
        /// </summary>
        private RegionRepo regionRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<RegionRepo>(); }
        }
        #endregion

        #region 通过子集ID查询所有父级数据
        /// <summary>
        /// 通过子集ID查询所有父级数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RegionInfoModel> GetRegionListBySubsetID(RegionRequest request)
        {
            var result = new RegionInfoModel();
            #region 参数判断
            if (request == null || request.ID < 1)
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 查询省市区数据

            var list = await regionRepo.GetRegionBySubsetID(id: request.ID);
            if (list != null)
            {
                var regionModelList = ModelConvertJson.ConvertModel<List<Region>, List<RegionModel>>(list);
                result.Data = regionModelList;
            }

            #endregion

            return result;
        }

        #endregion

        #region 通过父类ID查询所属父类的数据
        /// <summary>
        /// 通过父类ID查询所属父类的数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<RegionInfoModel> GetRegionListByParentID(GetRegionSubSetRequest request)
        {
            var result = new RegionInfoModel();
            #region 参数判断
            if (request == null || request.ParentID < 0)
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 查询数据
            var list = await regionRepo.GetRegionListByParentID(parentID: request.ParentID);
            if (list != null)
            {
                var regionModelList = ModelConvertJson.ConvertModel<List<Region>, List<RegionModel>>(list);
                result.Data = regionModelList;
            }
            #endregion

            return result;
        }

        #endregion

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
                provinces = await regionRepo.SearchRegion(request.provinceName, 1);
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
                citys = await regionRepo.SearchRegion(request.cityName, 2, parentIds);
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
                distincts = await regionRepo.SearchRegion(request.dintinctName, 3, parentIds);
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

        #region 通过子集名称查询所有父级数据
        /// <summary>
        /// 通过子集名称查询所有父级数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RegionInfoModel> GetRegionListByName(GetRegionListRequest request)
        {
            var result = new RegionInfoModel();
            #region 参数判断
            if (request == null || string.IsNullOrEmpty(request.Name))
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 查询省市区数据

            var list = await regionRepo.GetRegionByName(request.Name, request.Depth);
            if (list?.Count > 0)
            {
                var regionModelList = ModelConvertJson.ConvertModel<List<Region>, List<RegionModel>>(list);
                result.Data = regionModelList;
            }

            #endregion

            return result;
        }

        #endregion

    }
}
