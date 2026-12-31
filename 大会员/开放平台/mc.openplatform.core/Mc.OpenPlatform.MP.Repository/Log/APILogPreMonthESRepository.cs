using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.Repository.ElasticSearch;
using Mc.OpenPlatform.Repository.Mongo;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ESRepository
{
    /// <summary>
    /// 接口日志(上个月数据)
    /// </summary>
    public class APILogPreMonthESRepository_ES : OpenPlatformBaseRepository_ES<APILog, string>
    {
        /// <summary>
        /// type
        /// </summary>
        protected string _type = "openapilog";

        protected string _index = "openapilog202406";//_type + DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(-1).ToString("yyyyMM")
        /// <summary>
        /// 
        /// </summary>
        public APILogPreMonthESRepository_ES(string index, string type) : base(index, type)
        {
            _type = type;
            _index = index;
        }
        #region 查询

        /// <summary>
        /// 查询开放平台日志列表（ES查询）
        /// </summary>
        /// <param name="startTime">日志查询开始时间</param>
        /// <param name="endTime">日志查询结束时间</param>
        /// <param name="apiName">接口名</param>
        /// <param name="appID">appID</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="sign">Sign</param>
        /// <param name="traceId">TraceID</param>
        /// <param name="context">响应内容</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页大小</param>
        public async Task<Tuple<long, List<APILog>>> GetList_Async(string startTime, string endTime, string apiName, string appID, string publicKey, string sign, string traceId, string context, int pageIndex = 1, int pageSize = 10)
        {
            if (pageIndex > 1000)
            {
                pageIndex = 1000;
            }
            QueryContainer allQuery = new QueryContainer();
            if (!string.IsNullOrEmpty(startTime) && !string.IsNullOrEmpty(endTime))
            {
                //时间查询
                allQuery = allQuery && new QueryContainer(new DateRangeQuery() { Field = nameof(APILog.Time), GreaterThanOrEqualTo = Convert.ToDateTime(startTime).AddHours(-8), LessThanOrEqualTo = Convert.ToDateTime(endTime).AddHours(-8) });
            }
            if (!string.IsNullOrEmpty(apiName))
            {
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(APILog.APIName), Value = '*' + apiName + '*' });
            }
            if (!string.IsNullOrEmpty(appID))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(APILog.AppID), Value = appID });
            }
            if (!string.IsNullOrEmpty(publicKey))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(APILog.PublicKey), Value = publicKey });
            }
            if (!string.IsNullOrEmpty(sign))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(APILog.Sign), Value = sign });
            }
            if (!string.IsNullOrEmpty(traceId))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(APILog.TraceID), Value = traceId });
            }
            if (!string.IsNullOrEmpty(context))
            {
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(APILog.Context), Value = '*' + context.Replace(": ",":") + '*', });
            }
            var list = await base.GetListAsync_new(filterFunc: x => allQuery, sortExp: x => x.Time, sortType: SortOrder.Descending, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            //var list = await base.GetListAsync(filterFunc: x => allQuery, sortExp: x => x.Time, sortType: SortOrder.Descending, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<APILog>>(list.Item1, list.Item2);
        }

        #endregion

    }
}
