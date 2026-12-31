using MallCoo.Framework.MongoDB;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ICategoryRepository))]
    public class CategoryRepository : BaseRepository_Mongo<Category, long>, ICategoryRepository
    {
        public async Task<List<Category>> GetCategoryList(long mallID)
        {
            var list = await base.GetListAsync(x => x.MallId == mallID
                                    && x.Status == Mall.Enum.Status.Normal
                                    && x.InList, null,
                                    x => x.Weight,
                                    SortType.Descending);
            return list;
        }

        public Task<List<Category>> GetByIds(IEnumerable<long> cids)
        {
            var filter = Filter.In(nameof(Category.ID), cids);
            var projection = Projection.Include(nameof(Category.Name)).Include(nameof(Category.ID));
            return GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取所有的分类
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public async Task<List<Category>> GetAllCategories(List<long> mallIds)
        {
            var list = await base.GetListAsync(x => mallIds.Contains(x.MallId)
                                   && x.Status == Mall.Enum.Status.Normal
                                   && x.InList, null,
                                   x => x.Weight,
                                   SortType.Descending);
            return list;
        }
    }
}
