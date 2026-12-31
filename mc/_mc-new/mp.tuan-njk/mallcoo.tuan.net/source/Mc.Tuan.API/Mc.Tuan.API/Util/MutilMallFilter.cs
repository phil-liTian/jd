using System;
using System.Linq;
using Mc.Tuan.Const;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using SkyWalking.NetworkProtocol.V3;

namespace Mc.Tuan.API.Util
{
    /// <summary>
    /// 判断当前商场是否屏蔽了mallId
    /// </summary>
	public class MutilMallFilter
	{
        private static Tuan.Util.Log log = new Tuan.Util.Log(nameof(MutilMallFilter));
        private static IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();

        /// <summary>
        /// 检查商场是否可用
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static bool checkMall(long mallId,HttpRequest request)
        {
            try
            {
                if (request != null && request.Headers != null && request.Headers["host"].ToString() != null)
                {
                    string host = request.Headers["host"].ToString();
                    if (!string.IsNullOrEmpty(host) && !host.Contains("tuanapi"))
                    {
                        FilterMall filterMall = TradeCache.Instance().GetMemoryCache<FilterMall>(CacheConst.MutilMallIdFilter, 10);
                        if (filterMall==null|| string.IsNullOrEmpty(filterMall.filterMallIdList))
                        {
                            return true;
                        }
                        return !filterMall.filterMallIdList.Contains(mallId.ToString());
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error(ex,"解析host失败");
            }
            return true;
        }

        /// <summary>
        /// 设置过滤商场
        /// </summary>
        /// <param name="filterMallIdString"></param>
        public static void setMall(string filterMallIdString)
        {
            FilterMall filterMall = new FilterMall();
            filterMall.filterMallIdList = filterMallIdString;
            distributedCache.Set(CacheConst.MutilMallIdFilter,JsonConvert.SerializeObject(filterMall),TimeSpan.MaxValue);
        }


        public class FilterMall
        {
            public string filterMallIdList { get; set; }
        }
    }

   
}

