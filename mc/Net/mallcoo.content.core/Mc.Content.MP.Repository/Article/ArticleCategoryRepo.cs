using Mc.Content.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Mc.Content.BaseRepository.Mongo;
using Mallcoo.BzLog.AOP;
using System.Linq.Expressions;

namespace Mc.Content.MP.Repository
{
    public class ArticleCategoryRepo : ContentBaseRepository_Mongo<ArticleCategory, long>
    {
        /// <summary>
        /// 删除文章分类
        /// </summary>
        /// <param name="id">分类编号</param>
        /// <param name="userId">用户编号</param>
        /// <param name="userName">用户名</param>
        /// <returns></returns>
        public async Task RemoveCategoryAsync(long id, long userId, string userName)
        {
            await UpdateOneAsync(t => t.ID == id, Builders<ArticleCategory>.Update.Set(s => s.Status, Status.Deleted).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpdatorID, userId).Set(s => s.Updator, userName));
        }

        /// <summary>
        /// 更新文章分类的排序
        /// </summary>
        /// <param name="categoryList"></param>
        /// <returns></returns>
        public async Task UpdateSortNumAsync(IEnumerable<ArticleCategory> categoryList)
        {
            foreach (var item in categoryList)
            {
                await UpdateOneAsync(t => t.ID == item.ID, Builders<ArticleCategory>.Update.Set(s => s.SortNum, item.SortNum));
            }
        }

        /// <summary>
        /// 修改父节点
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task UpdateParentIDAsync(long mallID, long parentID)
        {
            var filter = Filter.And(Filter.Eq(nameof(ArticleCategory.MallID), mallID), Filter.Eq(nameof(ArticleCategory.ParentID), 0));
            var update = Update.Set(nameof(ArticleCategory.ParentID), parentID);
            await base.UpdateManyAsync(filter: filter, update: update);

            var filter1 = Filter.And(Filter.Eq(nameof(ArticleCategory.MallID), mallID), Filter.Eq(nameof(ArticleCategory.ParentID), -1));
            var update1 = Update.Set(nameof(ArticleCategory.ParentID), 0);
            await base.UpdateManyAsync(filter1, update1);
        }

        /// <summary>
        /// 修改内容分类
        /// </summary>
        /// <param name="id">分类编号</param>
        /// <param name="category">文章分类实体</param>
        /// <returns></returns>
        public async Task UpdateArticleCategory(long id, ArticleCategory category)
        {
            await UpdateOneAsync(t => t.ID == id, category);
        }

        /// <summary>
        /// 更新并记录日志
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="updateEntity"></param>
        /// <param name="isUpsert"></param>
        /// <param name="writeConcern"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 17, ConnName = "MongoDB_SP_Mall", DBName = "SP_Content", EntityName = "Mc.Content.Entity.ArticleCategory")]
        public new async Task<UpdateResult> UpdateOneAsync(Expression<Func<ArticleCategory, bool>> filterExp, ArticleCategory updateEntity, bool isUpsert = false, WriteConcern writeConcern = null)
        {
            return await base.UpdateOneAsync(filterExp, updateEntity, isUpsert, writeConcern);
        }
    }
}
