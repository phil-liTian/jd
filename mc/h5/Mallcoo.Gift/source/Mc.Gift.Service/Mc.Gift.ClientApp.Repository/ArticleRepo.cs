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
            var filter = Filter.Where(c => c.MallID == request.Mid && c.Status == ArticleStatus.Published && c.IsDisplayOnList);

            if (request.showArt == 1 && !request.SCID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CategoryID == request.CID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(c => c.SubCategoryID == request.SCID && c.CategoryID == request.CID));
            }
            var list = await GetListAsync(filter, null, Sort.Descending(c => c.Rank), request.PS, (request.PI - 1) * request.PS);
            return list;
        }

        /// <summary>
        /// 某个文章列表下面是否有文章
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="cid"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<bool> HasArticle(long mid, long cid, long? pid = null)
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

            var article = await GetAsync(filter);
            return article != null;
        }

        /// <summary>
        /// 文章详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Article> GetDetail(ArticleDetailRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.Mid && c.ID == request.ID);
            if (request.ispreview != 1)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == ArticleStatus.Published && c.IsDisplayOnList == true));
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
            var filter = Filter.Where(c => c.MallID == request.Mid && c.IsDisplayOnList == true && c.ID == request.ID);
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
            var filter = Filter.Where(c => c.MallID == request.Mid && c.IsDisplayOnList == true && c.ID == request.ID);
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
            var filter = Filter.Where(c => c.MallID == request.Mid && c.Status == ArticleStatus.Published && c.IsDisplayOnList && (c.Title.Contains(request.Name) || c.Summary.Contains(request.Name)));
            var list = await GetListAsync(filter, null, Sort.Descending(c => c.Rank), request.PS, (request.PI - 1) * request.PS);
            return list;
        }
    }
}
