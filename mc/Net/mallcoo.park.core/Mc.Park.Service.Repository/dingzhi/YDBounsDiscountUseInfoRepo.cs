using Elasticsearch.Net;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using Nest;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    public class YDBounsDiscountUseInfoRepo : ParkBaseRepository_Mongo<YDBounsDiscountUseInfo, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<YDBounsDiscountUseInfo> GetMemerRight(long mallID, long uid, string reqUnix, int status = 1)
        {
            var filter = GetFilter(mallID, uid, reqUnix, status);
            var model = await GetAsync(filter: filter, sort: Sort.Descending(x => x.CreateTime), readPreference: ReadPreference.Primary);
            return model;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<YDBounsDiscountUseInfo> GetFilter(long mallID, long uid, string reqUnix, int status = 1)
        {
            List<FilterDefinition<YDBounsDiscountUseInfo>> filterList = new List<FilterDefinition<YDBounsDiscountUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.UID == uid));
            if (!string.IsNullOrWhiteSpace(reqUnix))
            {
                filterList.Add(Filter.Where(x => x.ReqUnix == reqUnix));
            }
            if (status > 0)
            {
                filterList.Add(Filter.Where(x => x.Status == status));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<List<YDBounsDiscountUseInfo>> GetMemerRightList(long mallID, long uid, int status = 0)
        {
            var filter = GetListFilter(mallID, uid, status);
            var model = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.CreateTime), readPreference: ReadPreference.Primary);
            return model;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<YDBounsDiscountUseInfo> GetListFilter(long mallID, long uid, int status)
        {
            List<FilterDefinition<YDBounsDiscountUseInfo>> filterList = new List<FilterDefinition<YDBounsDiscountUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.UID == uid));
            if (status > 0)
            {
                filterList.Add(Filter.Where(x => x.Status == status));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
