using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场会员卡相关配置
    /// </summary>
    public class MallCardSettingRepo : ClientUserBase_OPLog_Repository_Mongo<MallCardSetting, string>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MallCardSetting>> GetMallCardList(IEnumerable<long> ids, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<MallCardSetting>> fieldlist = new List<FilterDefinition<MallCardSetting>>();
            if (ids!=null)
            {
                fieldlist.Add(Filter.In(x => x.MallID, ids));
            }
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取历史Count
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(IEnumerable<long> ids)
        {
            List<FilterDefinition<MallCardSetting>> fieldlist = new List<FilterDefinition<MallCardSetting>>();
            if (ids != null)
            {
                fieldlist.Add(Filter.In(x => x.MallID, ids));
            }
            var filter = Filter.And(fieldlist);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallCardSetting> GetMallCardSetting(long mallid)
        {
            var entity = await GetAsync(x => x.MallID==mallid);
            return entity;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MallCardSetting", IDFieldType = IDFieldType.ObjectId)]
        public override async Task UpdateAsync(Expression<Func<MallCardSetting, bool>> filterExp, MallCardSetting entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
