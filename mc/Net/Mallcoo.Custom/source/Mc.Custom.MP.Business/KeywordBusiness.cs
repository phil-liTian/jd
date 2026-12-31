using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 关键字
    /// </summary>
    public class KeywordBusiness
    {
        private static KeywordRepository keywordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<KeywordRepository>(); }
        }


        public static async Task<Keyword> GetKeywordById(long id)
        {
            return await keywordRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(Keyword model)
        {
            await keywordRepository.UpdateOneAsync(e => e.ID == model.ID, model);
        }

        public static async Task Insert(Keyword model)
        {
            await keywordRepository.InsertAsync(model);
        }

        public static async Task<Tuple<long, List<Keyword>>> GetKeywordList(long mallId, BusinessModule? module, Status? status, string keyword, int pageIndex, int pageSize)
        {
            var filter = KeywordRepository.Filter.Where(e => e.MallID == mallId && !e.IsDel);
            
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = KeywordRepository.Filter.And(filter, KeywordRepository.Filter.Where(e => e.Name.Contains(keyword)));
            }
            if (status.HasValue)
            {
                filter = KeywordRepository.Filter.And(filter, KeywordRepository.Filter.Where(e => e.Status == status));
            }

            var count = await keywordRepository.CountAsync(filter);
            var list = await keywordRepository.GetListAsync(filter, sort: KeywordRepository.Sort.Descending(e => e.Order), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<Keyword>>(count, list);
        }

        public static async Task<bool> UpdateKeywordStatus(Keyword keyword)
        {
            var filter = KeywordRepository.Filter.Where(e => e.ID == keyword.ID);
            var updator = Builders<Keyword>.Update.Set(e => e.Status, keyword.Status)
                  .Set(e => e.IsDel, keyword.IsDel).Set(e => e.UpdateTime, keyword.UpdateTime)
                .Set(e => e.UpdatorID, keyword.UpdatorID).Set(e => e.Updator, keyword.Updator);
            return await keywordRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
    }
}
