using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.ThridLog
{
    /// <summary>
    /// 第三方 日志
    /// </summary>
    public class ThridApiLogService
    {
        #region GetInstance
        private static Lazy<ThridApiLogService> _lazy = new Lazy<ThridApiLogService>(() => { return new ThridApiLogService(); });
        public static ThridApiLogService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ThridApiLogService() { }
        #endregion

        #region 仓储
        /// <summary>
        ///新第三方日志接口
        /// </summary>
        private ThirdApiLogRepository thirdApiLogRep => RepositoryContainer.Resolve<ThirdApiLogRepository>();
        #endregion

        /// <summary>
        /// 获取 traceId 
        /// </summary>
        /// <returns></returns>
        public string GetTraceID()
        {
            try
            {
                return Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
            }
            catch (Exception ex)
            {

                return "";
            }
        }

        /// <summary>
        /// 获取日志实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="apiType"></param>
        /// <param name="methodName"></param>
        /// <param name="url"></param>
        /// <param name="searchID"></param>
        /// <returns></returns>
        public ThirdApiLog GetLog(long mallId, ThirdApiType apiType, string method, string url, string searchID)
        {
            return new ThirdApiLog
            {
                ApiType = apiType,
                CreateTime = DateTime.Now,
                MallID = mallId,
                Url = url,
                SearchID = searchID,
                Method = method,
                TraceID = GetTraceID()
            };
        }

        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="log"></param>
        public void AddLog(ThirdApiLog log)
        {
            thirdApiLogRep.Insert(log);
        }
    }
}
