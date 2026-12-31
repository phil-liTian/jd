using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Content.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class ArticleRepo : ContentBaseRepository_Mongo<Article, long>
    {
        /// <summary>
        /// 文章列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<Article>> GetList(ArticleListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.Status == ArticleStatus.Published && c.IsDisplayOnList);

            if (request.showArt == 1 && !request.SCID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CategoryID == request.CID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(c => c.SubCategoryID == request.SCID && c.CategoryID == request.CID));
            }
            var list = await GetListAsync(filter, null, Sort.Descending(c => c.Rank).Descending(x => x.ID), request.PS, (request.PI - 1) * request.PS);
            return list;
        }

        /// <summary>
        /// 某个分类列表下面是否有文章
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="cid"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<long> ArticleCount(long mid, long cid, long? pid = null)
        {
            FilterDefinition<Article> filter = null;
            if (!pid.HasValue || pid <= 0)
            {
                filter = Filter.Where(c => c.MallID == mid && c.IsDisplayOnList == true && c.CategoryID == cid && c.Status == ArticleStatus.Published);
            }
            else
            {
                filter = Filter.Where(c => c.MallID == mid && c.IsDisplayOnList == true && c.CategoryID == pid.Value && c.SubCategoryID == cid && c.Status == ArticleStatus.Published);
            }

            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 文章详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Article> GetDetail(ArticleDetailRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ID == request.ID);
            if (request.ispreview != 1)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == ArticleStatus.Published));
            }
            else
            {
                //filter = Filter.And(filter, Filter.Where(c => c.Status == ArticleStatus.Draft || c.Status == ArticleStatus.Published));
            }
            var article = await GetAsync(filter);
            return article;
        }

        /// <summary>
        /// 增加阅读数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Article> ReadCount(ArticleDetailRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ID == request.ID);
            var update = Update.Inc("ReadCount", 1);
            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 给文章点赞
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task Like(ArticleLikeRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ID == request.ID);
            var update = Update.Inc("LikeCount", 1);
            await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 增加评论数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task CommentCount(long mid, long id)
        {
            var filter = Filter.Where(c => c.MallID == mid && c.ID == id);
            var update = Update.Inc("CommentCount", 1);
            await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 根据名字模糊插叙文章列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<Article>> GetListByName(ArticleListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.Status == ArticleStatus.Published && c.IsDisplayOnList && (c.Title.Contains(request.Name) || c.Summary.Contains(request.Name)));
            var list = await GetListAsync(filter, null, Sort.Descending(c => c.Rank), request.PS, (request.PI - 1) * request.PS);
            return list;
        }

        /// <summary>
        /// 按二级分类ID集合批量查询已发布文章
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="subCategoryIDs">二级分类ID集合</param>
        /// <param name="isDisplayOnList">是否只查列表展示的文章</param>
        /// <returns></returns>
        public async Task<List<Article>> GetListBySubCategoryIDs(long mallID, IEnumerable<long> subCategoryIDs, bool isDisplayOnList = true)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == ArticleStatus.Published);
            filter = Filter.And(filter, Filter.In(nameof(Article.SubCategoryID), subCategoryIDs.Cast<long?>()));
            if (isDisplayOnList)
            {
                filter = Filter.And(filter, Filter.Where(c => c.IsDisplayOnList));
            }
            var list = await GetListAsync(filter, null, Sort.Descending(c => c.Rank).Descending(c => c.ID));
            return list;
        }
    }
}
