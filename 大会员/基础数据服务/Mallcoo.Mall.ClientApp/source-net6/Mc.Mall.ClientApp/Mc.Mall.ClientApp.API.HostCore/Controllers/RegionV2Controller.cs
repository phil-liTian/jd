using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 省市区
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class RegionV2Controller : BaseApiController
    {
        private readonly RegionV2Service regionService;

        public RegionV2Controller(RegionV2Service regionService)
        {
            this.regionService = regionService;
        }

        //private static RegionService regionService = new RegionService();

        /// <summary>
        /// 获取省市区列表ByParentID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetRegionListResponse> GetListByParentID(GetRegionRequest request)
        {
            return regionService.GetListByParentID(request);
        }

        /// <summary>
        /// 获取省市区列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetRegionListV2Response> GetList()
        {
            return regionService.GetList();
        }

        /// <summary>
        /// 查询省市区数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<SearchRegionResponse>> Search(SearchRegionRequest request)
        {
            return regionService.Search(request);
        }
    }
}
