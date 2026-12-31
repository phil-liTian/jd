using Mc.Custom.Entity.Article;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.MP.Repository;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 内容管理 定制会员权益
    /// </summary>
    public class CustomMemberRightsBusiness
    {

        private static CustomMemberRightsRepository customMemberRightsRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CustomMemberRightsRepository>(); }
        }


        private static ArticleCategoryRepository articleCategoryRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ArticleCategoryRepository>(); }
        }



        /// <summary>
        /// 查询内容文章列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<CustomMemberRights>> GetList(long mallid)
        {
            var filter = CustomMemberRightsRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            var sort = CustomMemberRightsRepository.Sort.Descending(e => e.Rank);
            return await customMemberRightsRepository.GetListAsync(filter, sort: sort);
        }


        public static async Task<CustomMemberRights> GetCustomMemberRightsById(long id)
        {
            return await customMemberRightsRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(CustomMemberRights customMemberRights)
        {
            await customMemberRightsRepository.UpdateOneAsync(e => e.ID == customMemberRights.ID, customMemberRights);
        }

        public static async Task Insert(CustomMemberRights model)
        {
            await customMemberRightsRepository.InsertAsync(model);
        }

        /// <summary>
        /// 获取文章分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<List<ArticleCategory>> GetArticleCategory(long mallID)
        {

            var articleCategoryRoot = await articleCategoryRepository.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == 0 && t.IsRoot == true);
            if (articleCategoryRoot != null)
            {
                var articleCategory = await articleCategoryRepository.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == articleCategoryRoot.ID);

                return articleCategory;
            }
            return null;

        }
        /// <summary>
        /// 获取文章二级分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<List<ArticleCategory>> GetArticleSubCategory(long mallID,long CategoryID)
        {

            var articleSubCategory = await articleCategoryRepository.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == CategoryID);

            if (articleSubCategory != null)
            {

                return articleSubCategory;
            }
            return null;

        }

    }
}
