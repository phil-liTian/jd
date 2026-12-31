using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    /// <summary>
    /// 省市县数据接口
    /// </summary>
    public class RegionController : BaseApiController
    {
        /// <summary>
        /// 省市区数据
        /// </summary>
        private RegionInfoService regionSer = new RegionInfoService();

        #region 通过子集ID查询所属父类的数据
        /// <summary>
        /// 通过子集ID查询所属父类的数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RegionInfoModel> GetRegionListBySubsetID(RegionRequest request)
        {
            return await regionSer.GetRegionListBySubsetID(request: request);
        }
        #endregion

        #region 通过父类ID查询子集数据
        /// <summary>
        /// 通过父类ID查询子集数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RegionInfoModel> GetRegionListByParentID(GetRegionSubSetRequest request)
        {
            return await regionSer.GetRegionListByParentID(request: request);
        }
        #endregion

        /// <summary>
        /// 查询省市区数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<SearchRegionResponse>> Search(SearchRegionRequest request)
        {
            return regionSer.Search(request);
        }

        #region 通过子集名称查询所有父级数据
        /// <summary>
        /// 通过子集ID查询所属父类的数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RegionInfoModel> GetRegionListByName(GetRegionListRequest request)
        {
            return await regionSer.GetRegionListByName(request: request);
        }
        #endregion

    }
}
