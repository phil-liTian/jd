using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class CrmOneUpgradeThreeSettingRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<Entity.CrmOneUpgradeThreeSetting, long>
    {

        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_CrmOneUpgradeThreeSetting", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.CrmOneUpgradeThreeSetting")]
        public override async Task UpdateAsync(Expression<Func<CrmOneUpgradeThreeSetting, bool>> filterExp, CrmOneUpgradeThreeSetting entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }

        public Task<List<Entity.CrmOneUpgradeThreeSetting>> GetList(string keywords, string crmType, string upStatus,List<long> mallIDList, int pageIndex, int pageSize, Status? status = null)
        {
            var filter = GetFilter(keywords, crmType, upStatus, mallIDList, status);
            return GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
        }

        public Task<long> GetCount(string keywords, string crmType, string upStatus, List<long> mallIDList, Status? status = null)
        {
            var filter = GetFilter(keywords, crmType, upStatus, mallIDList, status);
            return CountAsync(filter);
        }

        public FilterDefinition<Entity.CrmOneUpgradeThreeSetting> GetFilter(string keywords, string crmType, string upStatus, List<long> mallIDList, Status? status = null)
        {
            List<FilterDefinition<Entity.CrmOneUpgradeThreeSetting>> filterList = new List<FilterDefinition<Entity.CrmOneUpgradeThreeSetting>>();

        
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status));
            }
            else
            {
                filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            }

            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallIDList));
            }

            if (!string.IsNullOrWhiteSpace(crmType))
            {
                int myCrmType;
                if (int.TryParse(crmType, out myCrmType))
                {
                    filterList.Add(Filter.Eq(x=>x.CRMType,myCrmType));
                }
            }

            if (!string.IsNullOrWhiteSpace(upStatus))
            {
                int myupStatus;
                if (int.TryParse(upStatus, out myupStatus))
                {
                    filterList.Add(Filter.Eq(x => x.UpgradeStatus, myupStatus));
                }
            }

            if (!string.IsNullOrEmpty(keywords))
            {
                keywords = keywords.Replace("+", "\\+");

                long mallid;
                if (long.TryParse(keywords, out mallid))
                {
                    filterList.Add(Filter.Where(t => t.MallName.Contains(keywords) || t.MallID == mallid));
                }
                else
                {
                    filterList.Add(Filter.Where(t => t.MallName.Contains(keywords)));
                }

              
            }
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
