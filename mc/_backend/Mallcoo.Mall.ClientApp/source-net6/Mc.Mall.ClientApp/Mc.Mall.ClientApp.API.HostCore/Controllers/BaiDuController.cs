using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 百度
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class BaiDuController : BaseApiController
    {
        private readonly BaiDuService bdService;

        public BaiDuController(BaiDuService bdService)
        {
            this.bdService = bdService;
        }

        /// <summary>
        /// 根据MallID获取百度统计（先取cache，取不到cache取库，然后存cache）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBaiDuStatisticsResponse> GetStatisticsByMallID(GetBaiDuStatisticsRequest request)
        {
            GetBaiDuStatisticsResponse result = new GetBaiDuStatisticsResponse();
            result.Data = new BaiDuStatisticsModel();

            if (request==null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //读取cache
            var cache = await Mc.Common.Cache.CommonCache.Instance.GetAsync(request.MallID, Common.Cache.CommonCache.CommonCacheEnum.BaiduStatistics);
            if (cache != null)
            {
                result.Data.CensusJs = cache;
            }
            else
            {
                var res = await bdService.GetStatisticsByMallID(request);
                if (res.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
                result.Data = res.Data;
                //写入cache
                await Mc.Common.Cache.CommonCache.Instance.SetAsync(request.MallID, Common.Cache.CommonCache.CommonCacheEnum.BaiduStatistics, result.Data.CensusJs.ToString());
            }
            return result;
        }
    }
}
