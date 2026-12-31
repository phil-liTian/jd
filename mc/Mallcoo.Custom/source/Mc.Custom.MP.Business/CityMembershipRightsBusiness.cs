using Mc.Custom.Entity.CityMembership;
using Mc.Custom.MP.Repository;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.YDYun;
using MongoDB.Repository;
using MongoDB.Driver;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 内容管理 定制会员权益
    /// </summary>
    public class CityMembershipRightsBusiness
    {

        private static CityMembershipRightsRepository cityMembershipRightsRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CityMembershipRightsRepository>(); }
        }

        private static ArticleCategoryRepository articleCategoryRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ArticleCategoryRepository>(); }
        }

        private static CityMedalRepository cityMedalRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CityMedalRepository>(); }
        }


        private static AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        /// <summary>
        /// 生成权益编码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateMembershipRightNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("CityMembershipRights", "MembershipRightNo", mallID);
        }


        /// <summary>
        /// 查询内容文章列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<CityMembershipRights>> GetList(long mallid)
        {
            var filter = CityMembershipRightsRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            var sort = CityMembershipRightsRepository.Sort.Descending(e => e.Rank);
            return await cityMembershipRightsRepository.GetListAsync(filter, sort: sort);
        }

        public static async Task<Tuple<long, List<CityMembershipRights>>> GetListByParameters(long mallId, string name, long? cityMedalID, Status? status, int pageIndex = 0, int pageSize = 10)
        {

            var filter = CityMembershipRightsRepository.Filter.Where(e => e.MallID == mallId && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            if (!string.IsNullOrEmpty(name))
            {
                filter = CityMembershipRightsRepository.Filter.And(filter, CityMembershipRightsRepository.Filter.Where(e => e.Title.Contains(name)));
            }
            if (cityMedalID.HasValue)
            {
                filter = CityMembershipRightsRepository.Filter.And(filter, CityMembershipRightsRepository.Filter.Where(e => e.CityMedalID == cityMedalID));
            }
            if (status.HasValue)
            {
                filter = CityMembershipRightsRepository.Filter.And(filter, CityMembershipRightsRepository.Filter.Where(e => e.Status == status));
            }
            if (pageIndex == 0)
            {
                var allList = await cityMembershipRightsRepository.GetListAsync(filter, sort: CityMembershipRightsRepository.Sort.Descending(e => e.Rank));
                return new Tuple<long, List<CityMembershipRights>>(0, allList);
            }

            var count = await cityMembershipRightsRepository.CountAsync(filter);
            var list = await cityMembershipRightsRepository.GetListAsync(filter, sort: CityMembershipRightsRepository.Sort.Descending(e => e.Rank).Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<CityMembershipRights>>(count, list);

        }


        public static async Task<CityMembershipRights> GetCityMembershipRightsById(long id)
        {
            return await cityMembershipRightsRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(CityMembershipRights customMemberRights)
        {
            await cityMembershipRightsRepository.UpdateOneAsync(e => e.ID == customMemberRights.ID, customMemberRights);
        }

        public static async Task Insert(CityMembershipRights model)
        {
            model.UpdateTime = DateTime.Now;
            await cityMembershipRightsRepository.InsertAsync(model);
        }

        ///// <summary>
        ///// 获取文章分类
        ///// </summary>
        ///// <param name="model"></param>
        ///// <returns></returns>
        //public static async Task<List<ArticleCategory>> GetArticleCategory(long mallID)
        //{

        //    var articleCategoryRoot = await articleCategoryRepository.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == 0 && t.IsRoot == true);
        //    if (articleCategoryRoot != null)
        //    {
        //        var articleCategory = await articleCategoryRepository.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == articleCategoryRoot.ID);

        //        return articleCategory;
        //    }
        //    return null;

        //}
        ///// <summary>
        ///// 获取文章二级分类
        ///// </summary>
        ///// <param name="model"></param>
        ///// <returns></returns>
        //public static async Task<List<ArticleCategory>> GetArticleSubCategory(long mallID, long CategoryID)
        //{

        //    var articleSubCategory = await articleCategoryRepository.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == CategoryID);

        //    if (articleSubCategory != null)
        //    {

        //        return articleSubCategory;
        //    }
        //    return null;

        //}

        #region 查询城市勋章
        /// <summary>
        /// 查询城市勋章列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<CityMedal>> GetCityMedalList(long mallid)
        {
            var filter = CityMedalRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            var sort = CityMedalRepository.Sort.Descending(e => e.Rank).Descending(e => e.UpdateTime);
            return await cityMedalRepository.GetListAsync(filter, sort: sort);
        }


        public static async Task<Tuple<long, List<CityMedal>>> GetCityMedalListByParameters(long mallId, string name, Status? status, int pageIndex = 0, int pageSize = 10)
        {

            var filter = CityMedalRepository.Filter.Where(e => e.MallID == mallId && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            if (!string.IsNullOrEmpty(name))
            {
                filter = CityMedalRepository.Filter.And(filter, CityMedalRepository.Filter.Where(e => e.Title.Contains(name)));
            }
            if (status.HasValue)
            {
                filter = CityMedalRepository.Filter.And(filter, CityMedalRepository.Filter.Where(e => e.Status == status));
            }
            if (pageIndex == 0)
            {
                var allList = await cityMedalRepository.GetListAsync(filter, sort: CityMedalRepository.Sort.Descending(e => e.Rank));
                return new Tuple<long, List<CityMedal>>(0, allList);
            }

            var count = await cityMedalRepository.CountAsync(filter);
            var list = await cityMedalRepository.GetListAsync(filter, sort: CityMedalRepository.Sort.Descending(e => e.Rank).Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<CityMedal>>(count, list);

        }


        public static async Task<CityMedal> GetCityMedalById(long id)
        {
            return await cityMedalRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task UpdateCityMedal(CityMedal cityMedal)
        {
            await cityMedalRepository.UpdateOneAsync(e => e.ID == cityMedal.ID, cityMedal);
        }

        public static async Task InsertCityMedal(CityMedal model)
        {
            model.UpdateTime = DateTime.Now;
            await cityMedalRepository.InsertAsync(model);
        }


        #endregion


    }
}
