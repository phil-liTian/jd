using Mc.Tuan.Util.Cache;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// 相关缓存命中情况
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class StatisticsController : ControllerBase
    {
        /// <summary>
        /// 获取统计数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<string> GetStatistics()
        {
            return TradeCache.Instance().GetStatistics();
        }
    }
}
