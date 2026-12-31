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
    public class MallCategoryRepo : MallBase_OPLog_Repository_Mongo<MallCategory, long>
    {
        #region 列表
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parentId">父code</param>
        /// <param name="categoryTag">所属品类 </param>
        /// <param name="level">大于等于0才做为条件</param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetList(long mallID, string name = null, long? parentId = null, int? level=null, int? status=1, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID: mallID, name: name, parentId: parentId,level: level, status: status);
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.ParentID).Descending(t => t.Order), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 总条数
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<int> GetCount(long mallID, string name = null, long? parentId = null, int? level = null, int? status = 1)
        {
            var filter = GetFilter(mallID: mallID, name: name, parentId: parentId, level: level, status: status);
            var list = await GetListAsync(filter);
            var count = 0;
            if (list != null && list.Count > 0)
            {
                count = list.Count;
            }
            return count;
        }
        #endregion

        #region 根据条件查询
        /// <summary>
        /// 根据条件查询单条信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<MallCategory> Get(long mallID, int code, int?status = 1)
        {
            var filter = GetFilter(mallID: mallID, status: status, code: code);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据条件判断是否有此信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="code"></param>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<MallCategory> GetExists(int parentID,long id, int code, long? mallId = null,int status=-1)
        {
            List<FilterDefinition<MallCategory>> filterList = new List<FilterDefinition<MallCategory>>();
            if (parentID>0)
            {
                filterList.Add(Filter.Gt(nameof(MallCategory.ParentID), 0));
            }
            else
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.ParentID), 0));
            }
            filterList.Add(Filter.Eq(nameof(MallCategory.Code), code));
            filterList.Add(Filter.Ne(nameof(MallCategory.Status), status));
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.MallID), mallId.Value));
            }
            if (id != 0)
            {
                filterList.Add(Filter.Ne(nameof(MallCategory.ID), id));
            }
            var filter = Filter.And(filterList);

            var item = await GetAsync(filter);
            return item;
        }
        #endregion

        /// <summary>
        /// 获取【全部、all】业态
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallCategory> GetTheAll(long mallID)
        {
            var filter = GetFilter(mallID: mallID,code:0, parentId: -1);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parentId">父code</param>
        /// <param name="categoryTag">所属品类</param>
        /// <param name="level">大于等于0才做为条件</param>
        /// <param name="status"></param>
        /// <returns></returns>
        public FilterDefinition<MallCategory> GetFilter(long mallID, string name = null, int? code = null, long? parentId = null, int? level = null, int?status=1)
        {
            List<FilterDefinition<MallCategory>> filterList = new List<FilterDefinition<MallCategory>>();

            filterList.Add(Filter.Eq(nameof(MallCategory.MallID), mallID));
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.Status), status));
            }
            else
            {
                filterList.Add(Filter.Ne(nameof(MallCategory.Status),Status.Deleted));
            }
            if (!string.IsNullOrWhiteSpace(name))
            {
                filterList.Add(Filter.Where(x=>x.Name.Contains(name)));
            }
            if (code.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.Code), code));
            }
            else
            {
                filterList.Add(Filter.Gt(nameof(MallCategory.Code), 0));
            }
            if (parentId.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.ParentID), parentId.Value));
            }
            if (level.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.Level), level));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        #region 查询商场下所有非删除业态数据
        /// <summary>
        /// 查询商场下所有非删除业态数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetNormalList(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Or(
                                       Filter.Eq(x => x.Status, Status.Normal),
                                       Filter.Eq(x => x.Status, Status.Freezed)
                                    )
                );
            var projection = Projection.Include(x => x.MallID)
                                       .Include(x => x.Code)
                                       .Include(x => x.Name);
            return await base.GetListAsync(filter:filter,projection: projection);
        }
        #endregion
    }
}
