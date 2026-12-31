using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    /// <summary>
    /// 接口日志
    /// </summary>
    public class APILogRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<APILog, string>
    {
        #region 查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="apiName">接口名称</param>
        /// <param name="traceId">追踪Id</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<APILog>,long>> GetList_Async(string Id,string publicKey,string apiName,string traceId,int pageIndex=1,int pageSize=10)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(Id))
            {
                filter = Filter.Eq(nameof(APILog.ID), Id);
            }
            if (!string.IsNullOrEmpty(publicKey))
            {
                filter = filter & Filter.Eq(nameof(APILog.PublicKey), publicKey);
            }
            if (!string.IsNullOrEmpty(apiName))
            {
                filter = filter & Filter.Eq(nameof(APILog.APIName), apiName);
            }
            if (!string.IsNullOrEmpty(traceId))
            {
                filter = filter & Filter.Eq(nameof(APILog.TraceID), traceId);
            }
            long count = await base.CountAsync(filter: filter);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), skip: skip, limit: pageSize);
            return new Tuple<List<APILog>, long>(list, count);
        }

        #endregion

        #region 通过TracID查询

        /// <summary>
        /// 通过TracID查询
        /// </summary>
        /// <param name="traceIdList"></param>
        /// <returns></returns>
        private async Task<List<APILog>> GetListByTraceId(List<string> traceIdList)
        {
            var filter = Filter.In(nameof(APILog.TraceID), traceIdList);
            return await base.GetListAsync(filter: filter);
        }

        #endregion

        #region 

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="list"></param>
        /// <param name="backList"></param>
        /// <returns></returns>
        public async Task<List<APILog>> GetNormalList(List<APILog> list,List<APILog> backList)
        {
            if(list!=null && list.Count > 0)
            {
                var traceIdList = list.Select(o => o.ID).ToList();
                var apiLogList = await GetListByTraceId(traceIdList: traceIdList);
                if(apiLogList!=null && apiLogList.Count > 0)
                {
                    backList.AddRange(apiLogList);
                    await GetNormalList(list: apiLogList, backList: backList);
                }
            }
            return backList;
        }

        #endregion 

    }
}
