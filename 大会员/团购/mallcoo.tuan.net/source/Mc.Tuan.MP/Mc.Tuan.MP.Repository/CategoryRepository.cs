using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 团购分类
    /// </summary>
    [DependencyIoc(typeof(CategoryRepository))]
    public class CategoryRepository : BaseRepository_Mongo<Category, long>
    {

        /// <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<Category> filter;

        #region 查询

        ///// <summary>
        ///// 查询团购分类
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <param name="skip"></param>
        ///// <param name="limit"></param>
        ///// <returns></returns>
        //public async Task<Tuple<List<Category>,long>> GetList(Category entity,int skip=0,int limit=10)
        //{
        //    long count = await GetSelectWhere(entity: entity);

        //    var list =await base.GetListAsync(filter: filter, skip: skip, limit: limit);

        //    return new Tuple<List<Category>, long>(list, count);
        //}

        ///// <summary>
        ///// 获取查询条件并返回记录条数
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public async Task<long> GetSelectWhere(Category entity)
        //{
        //    filter = Filter.Eq(nameof(Category.IsDeleted), entity.IsDeleted);
        //    ///拼接条件

        //    return await base.CountAsync(filter: filter);
        //}

        /// <summary>
        /// 查询团购分类
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Category>, long>> GetList(long mallID, string keyword, int pageIndex, int pageSize)
        {
            long count = await GetFilter(mallID, keyword);

            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<Category>, long>(list, count);
        }

        /// <summary>
        /// 查询团购分类不分页
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<Category>> GetList(long mallID, long? parentId = null)
        {
            long count = await GetFilter(mallID: mallID, parentId: parentId);

            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID));

            return list;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="isDelete"></param>
        /// <returns></returns>
        public async Task<long> GetFilter(long mallID, string keyword = "", Status? status = null, long? parentId = null)
        {
            List<FilterDefinition<Category>> filterList = new List<FilterDefinition<Category>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID && x.Status != Mall.Enum.Status.Deleted));
            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(keyword)));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Where(x => x.Status == status.Value));
            }
            if (parentId.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ParentId == parentId.Value));
            }

            filter = Filter.And(filterList);
            return await base.CountAsync(filter: filter);
        }

        /// <summary>
        /// 判断团购分类名称是否已经存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? id, long mallID, string name)
        {
            var filter = Filter.Eq(nameof(Category.MallId), mallID) & Filter.Eq(nameof(Category.Name), name) & Filter.Ne(nameof(Category.Status), Status.Deleted);
            if (id.HasValue)
            {
                filter = filter & Filter.Where(x => x.ID != id);
            }
            return (await base.GetAsync(filter: filter)) != null;
        }

        public Task<List<Category>> GetByIds(IEnumerable<long> cids)
        {
            var filter = Filter.In(nameof(Category.ID), cids);
            var projection = Projection.Include(nameof(Category.Name)).Include(nameof(Category.ID));
            return GetListAsync(filter, projection);
        }

        #endregion

        #region 修改

        ///// <summary>
        ///// 修改是否列表中展示
        ///// </summary>
        ///// <param name="id">分类ID</param>
        ///// <param name="inList">列表中展示否</param>
        ///// <returns></returns>
        //public async Task<bool> UpInList(long id, bool inList)
        //{
        //    var filter = Filter.Eq(nameof(Category.ID), id);
        //    var update = Update.Set(nameof(Category.InList), inList);
        //    return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        //}

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCategory(Category entity)
        {
            var filter = Filter.Eq(nameof(Category.ID), entity.ID);
            var update = Update.Set(nameof(Category.Name), entity.Name).Set(nameof(Category.InList), entity.InList).Set(nameof(Category.Weight), entity.Weight).Set(nameof(Category.Image), entity.Image).Set(nameof(Category.Des), entity.Des);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改是否列表内显示
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateInList(long id, bool inList)
        {
            var filter = Filter.Eq(nameof(Category.ID), id);
            var update = Update.Set(nameof(Category.InList), inList);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改团购数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> UpdateTuanCount(long id, int tuanCount = 1)
        {
            var filter = Filter.Eq(nameof(Category.ID), id);
            var update = Update.Inc(nameof(Category.TuanCount), tuanCount);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改团购分类状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeStatus(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(Category.ID), id);
            var update = Update.Set(nameof(Category.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        #endregion 

    }
}
