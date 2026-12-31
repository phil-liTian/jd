using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Article;


namespace Mc.Custom.ClientApp.Repository.Article
{
    public class CustomMemberRightsRepo : CustomBaseRepository_Mongo<CustomMemberRights, long>
    {
        /// <summary>
        /// 查找定制会员权益文章
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<CustomMemberRights> GetCustomMemberRightsByID(long mallID, long articleId)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == articleId));
        }


        public async Task<List<CustomMemberRights>> GetList(long mallID, long categoryID)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && !x.IsDel && x.Status == Mc.Mall.Enum.Status.Normal && x.CategoryID == categoryID, null, x => x.Rank, MongoDB.Repository.SortType.Descending);
            return list;
        }

        public async Task<List<CustomMemberRights>> GetListBySubCID(long mallID, long categoryID, int subCID)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && !x.IsDel && x.Status == Mc.Mall.Enum.Status.Normal && x.CategoryID == categoryID && x.SubCategoryIDs.Contains(subCID), null, x => x.Rank, MongoDB.Repository.SortType.Descending);
            return list;
        }
    }
}
