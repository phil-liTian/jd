using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Other
{
    /// <summary>
    /// 省市区相关
    /// </summary>
    public class RegionBusiness
    {
        #region GetInstance
        private static Lazy<RegionBusiness> _lazy = new Lazy<RegionBusiness>(() => { return new RegionBusiness(); });
        public static RegionBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private RegionBusiness() { }


        #endregion

        #region 仓储

        /// <summary>
        /// 省市区
        /// </summary>
        RegionRepository regionRep => MongoDB.Repository.RepositoryContainer.Resolve<RegionRepository>();

        #endregion

        /// <summary>
        /// 获取省市区数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetRegionDTO> GetRegions(GetRegionRequest request)
        {
            var result = new ResponseModel<GetRegionDTO>();
            var data = new GetRegionDTO();
            if (request.Depth <= 0 && request.ParentID <= 0) {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            if (request.Depth > 4) {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            if (request.Depth > 0)
            {
                for (int i = 0; i < request.Depth; i++)
                {
                    int depath = i + 1;
                    var regions = regionRep.GetList(x => x.Depth == depath).ToList();
                    var regionModels = ModelConverter.ConvertObject<List<Region>, List<RegionSModel>>(regions);
                    if (depath == 1)
                    {
                        data.ProvinceList = regionModels;
                    }
                    else if (depath == 2)
                    {
                        data.CityList = regionModels;
                    }
                    else if (depath == 3)
                    {
                        data.CountyList = regionModels;
                    }
                    else if (depath == 4)
                    {
                        data.TownList = regionModels;
                    }
                }
            }
            else {
                var region = regionRep.Get(request.ParentID);
                if (region == null) {
                    result.Code = -1;
                    result.Message = "参数错误，未查询到指定数据";
                    return result;
                }
                var regions = regionRep.GetList(r => r.Depth == region.Depth+1 && r.ParentID == request.ParentID).ToList();
                var regionModels = ModelConverter.ConvertObject<List<Region>, List<RegionSModel>>(regions);
                if (region.Depth == 1) {
                    data.CityList = regionModels;
                }
                else if (region.Depth == 2)
                {
                    data.CountyList = regionModels;
                }
                else if (region.Depth == 3)
                {
                    data.TownList = regionModels;
                }
            }
            result.Data = data;
            return result;
            
        }

    }
}
