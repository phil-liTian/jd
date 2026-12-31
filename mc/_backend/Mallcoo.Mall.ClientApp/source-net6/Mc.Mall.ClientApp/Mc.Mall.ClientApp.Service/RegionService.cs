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
    public class RegionService
    {
        private static List<RegionModelV2> regionmodel;
        
        private readonly RegionRepo regionReop;

        public RegionService(RegionRepo regionReop)
        {
            this.regionReop = regionReop;
        }

        /// <summary>
        /// 获取省市区列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetRegionListResponse> GetList(GetRegionRequest request)
        {
            GetRegionListResponse result = new GetRegionListResponse();
            var list = await regionReop.GetListAsync(x => x.ParentID == request.ParentID);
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

        public async Task<GetRegionListV2Response> GetListV2()
        {
            GetRegionListV2Response result = new GetRegionListV2Response();
            result.Data = new List<RegionModelV2>();
            if (regionmodel != null)
            {
                result.Data = regionmodel;
                return result;
            }

            var list = await regionReop.GetListAsync(sortExp: x => x.ID, sortType: SortType.Ascending);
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
    }
}
