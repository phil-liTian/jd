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
    public class RegionController : BaseApiController
    {
        private readonly RegionService regionService;

        public RegionController(RegionService regionService)
        {
            this.regionService = regionService;
        }

        /// <summary>
        /// 获取省市区列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetRegionListResponse> GetList(GetRegionRequest request)
        {
            return regionService.GetList(request);
        }

        /// <summary>
        /// 获取省市区全部数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetRegionListV2Response> GetListV2()
        {
            return regionService.GetListV2();
        }
    }
}
