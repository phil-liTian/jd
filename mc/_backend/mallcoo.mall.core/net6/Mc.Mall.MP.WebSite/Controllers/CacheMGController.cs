using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Cache;
using Mc.Mall.Cache.MpIndex;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 缓存管理
    /// </summary>
    public class CacheMGController : BaseController
    {
        /// <summary>
        /// MP首页 "数据统计" 缓存清除
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public string RemoveCache(long mallID)
        {
            var msg = "缓存清空失败";

            var result= IndexSummaryCache.Instance.Remove(mallID);
            if (result) {
                msg = "缓存清空成功";
            }

            return msg;
        }

        /// <summary>
        /// 维保管理 "商场总用户数" 缓存清除
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public string RemoveTotalUsersCache(long mallID)
        {
            var msg = "缓存清空失败";

            var result = MainTenanceCache.Instance.Remove("TotalUsers" + mallID);
            if (result)
            {
                msg = "缓存清空成功";
            }

            return msg;
        }
    }
}