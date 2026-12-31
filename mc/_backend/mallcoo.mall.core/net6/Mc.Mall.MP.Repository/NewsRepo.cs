using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class NewsRepo : MallBase_OPLog_Repository_Mongo<News, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="status"></param>
        /// <param name="sf"></param>
        /// <returns></returns>
        public async Task<List<News>> GetList(string title, int? categoryID, bool isPubDate = false, Status? status = Status.Normal, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(title, categoryID, isPubDate, status);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.PubDateStart).Descending(t => t.UpdateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取列表(合并条件 categoryID为1,2的情况)
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="status"></param>
        /// <param name="sf"></param>
        /// <returns></returns>
        public async Task<List<News>> GetNoticeList(string title, int? categoryID, bool isPubDate = false, Status? status = Status.Normal, int pageIndex = 1, int pageSize = 10,bool mpIndex =false)
        {
            var filter = GetNoticeFilter(title, categoryID, isPubDate, status, mpIndex);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.PubDateStart), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 总条数
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<int> GetCount(string title,int? categoryID, bool isPubDate = false, Status? status = Status.Normal)
        {
            var filter = GetFilter(title, categoryID, isPubDate,status);
            var list = await GetListAsync(filter);
            var count = 0;
            if(list!=null && list.Count>0)
            {
                count = list.Count;
            }
            return count;
        }
        /// <summary>
        /// 总条数
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="isPubDate">是否是发布时间</param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<long> GetNoticeCount(string title, int? categoryID, bool isPubDate = false, Status? status = Status.Normal)
        {
            var filter = GetNoticeFilter(title, categoryID, isPubDate, status);
            return await base.CountAsync(filter);
        }

        public FilterDefinition<News> GetFilter(string title, int? categoryID, bool isPubDate = false, Status? status = Status.Normal)
        {
            List<FilterDefinition<News>> filterList = new List<FilterDefinition<News>>();

            filterList.Add(Filter.Gte(x => x.ID, 0));
            if (!isPubDate)
            {
                filterList.Add(Filter.Lt(x => x.PubDateStart, DateTime.Now));
                filterList.Add(Filter.Gt(x => x.PubDateEnd, DateTime.Now));
            }

            if (!string.IsNullOrEmpty(title))
            {
                filterList.Add(Filter.Where(x => x.Title.Contains(title)));
            }
            if (categoryID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CategoryID, categoryID.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 获取公告条件
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="categoryID">类别ID</param>
        /// <param name="isPubDate">是否是发布时间</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public FilterDefinition<News> GetNoticeFilter(string title, int? categoryID = null, bool isPubDate = false, Status? status = Status.Normal, bool mpIndex = false)
        {
            List<FilterDefinition<News>> filterList = new List<FilterDefinition<News>>();

            filterList.Add(Filter.Gte(x => x.ID, 0));
            if (!isPubDate)
            {
                filterList.Add(Filter.Lt(x => x.PubDateStart, DateTime.Now));
                //filterList.Add(Filter.Gt(x => x.PubDateEnd, DateTime.Now)); 去除发布结束时间
            }

            if (!string.IsNullOrEmpty(title))
            {
                filterList.Add(Filter.ElemMatch(x => x.Title, title));
            }
            if (categoryID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CategoryID, categoryID.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            if (mpIndex)//MP后台首页仅查询 1|运营平台 4|云CRM的公告
            {
                var filterNew = Filter.Or(Filter.Eq(x => x.PlatformID, 1), Filter.Eq(x => x.PlatformID, 4), Filter.Eq(x => x.PlatformID, null));
                filterList.Add(filterNew);
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
