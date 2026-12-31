using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class CategoryRepo : ContentBaseRepository_Mongo<ArticleCategory, long>
    {
        /// <summary>
        /// 分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ArticleCategory>> GetList(CategoryListRequest request, long rootID)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.Status == Mall.Enum.Status.Normal && c.IsHide == false);
            if (request.PID.HasValue && request.PID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.ParentID == request.PID.Value));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(c => c.ParentID == rootID));
            }
            var category = await GetListAsync(filter, null, Sort.Ascending(c => c.SortNum), request.PS, (request.PI - 1) * request.PS);
            return category;
        }


        /// <summary>
        /// 某个分类是否有子分类
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<long> SubCategoryCount(long mid, long id)
        {
            var filter = Filter.Where(c => c.MallID == mid && c.Status == Mall.Enum.Status.Normal && c.IsHide == false && c.ParentID == id);
            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 获取分类详情
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="showArt">是否在该分类影藏的情况下也显示文章</param>
        /// <returns></returns>
        public async Task<ArticleCategory> GetDetail(long mid, long id, int showArt = 0)
        {
            var filter = Filter.Where(c => c.MallID == mid && c.Status == Mall.Enum.Status.Normal && c.ID == id);
            if (showArt == 0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.IsHide == false));
            }
            var category = await GetAsync(filter);
            return category;
        }

        public async Task<long> GetRoot(long mid)
        {
            var filter = Filter.Where(c => c.MallID == mid && c.Status == Mall.Enum.Status.Normal && c.ParentID == 0);
            var category = await GetAsync(filter);
            return category != null ? category.ID : -1L;
        }

        /// <summary>
        /// 按分类ID集合批量查询分类
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="ids">分类ID集合</param>
        /// <returns></returns>
        public async Task<List<ArticleCategory>> GetListByIDs(long mid, IEnumerable<long> ids)
        {
            var filter = Filter.And(
                Filter.Where(c => c.MallID == mid),
                Filter.In(nameof(ArticleCategory.ID), ids)
            );
            var list = await GetListAsync(filter, null, Sort.Ascending(c => c.SortNum));
            return list;
        }
    }
}
