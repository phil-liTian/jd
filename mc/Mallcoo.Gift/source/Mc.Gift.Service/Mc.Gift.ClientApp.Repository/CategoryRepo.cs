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
        public async Task<List<ArticleCategory>> GetList(CategoryListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.Mid && c.Status == Mall.Enum.Status.Normal && c.IsHide == false);
            if (request.PID.HasValue && request.PID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.ParentID == request.PID.Value));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(c => c.ParentID == 0));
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
        public async Task<bool> HasSub(long mid, long id)
        {
            var filter = Filter.Where(c => c.MallID == mid && c.Status == Mall.Enum.Status.Normal && c.IsHide == false && c.ParentID == id);
            var count = await CountAsync(filter);
            return count > 0;
        }

        /// <summary>
        /// 获取分类详情
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="showArt">是否显示文章</param>
        /// <returns></returns>
        public async Task<ArticleCategory> GetDetail(long mid, long id, int showArt = 0)
        {
            var filter = Filter.Where(c => c.MallID == mid && c.Status == Mall.Enum.Status.Normal && c.ID == id);
            if (showArt != 1)
            {
                filter = Filter.And(filter, Filter.Where(c => c.IsHide == false));
            }
            var category = await GetAsync(filter);
            return category;
        }
    }
}
