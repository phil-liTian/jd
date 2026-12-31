using Mc.Content.Entity;
using Mc.Mall.Enum;
using Mc.Mall.SharedRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Mc.Content.BaseRepository.Mongo;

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
    }
}
