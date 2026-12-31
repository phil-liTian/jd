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
    public class CrmTwoUpgradeThreeSettingRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<Entity.CrmTwoUpgradeThreeSetting, long>
    {

        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_CrmTwoUpgradeThreeSetting", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.CrmTwoUpgradeThreeSetting")]
        public override async Task UpdateAsync(Expression<Func<CrmTwoUpgradeThreeSetting, bool>> filterExp, CrmTwoUpgradeThreeSetting entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }

        public Task<List<Entity.CrmTwoUpgradeThreeSetting>> GetList(string subGroupIDName, string groupIDName, string crmType, string upStatus, string mallId, int pageIndex, int pageSize, Status? status = null)
        {
            var filter = GetFilter(subGroupIDName, groupIDName, crmType, upStatus, mallId, status);
            return GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
        }

        public Task<long> GetCount(string subGroupIDName, string groupIDName, string crmType, string upStatus, string mallId, Status? status = null)
        {
            var filter = GetFilter(subGroupIDName, groupIDName, crmType, upStatus, mallId, status);
            return CountAsync(filter);
        }

        public FilterDefinition<Entity.CrmTwoUpgradeThreeSetting> GetFilter(string subGroupIDName,string groupIDName, string crmType, string upStatus, string mallId, Status? status = null)
        {
            List<FilterDefinition<Entity.CrmTwoUpgradeThreeSetting>> filterList = new List<FilterDefinition<Entity.CrmTwoUpgradeThreeSetting>>();


            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status));
            }
            else
            {
                filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            }

            if (!string.IsNullOrWhiteSpace(mallId))
            {
                long mallId_long;
                if (long.TryParse(mallId, out mallId_long))
                {
                    BsonDocument mallQuery = BsonDocument.Parse("{\"MallList.MallID\":" + mallId_long + "}");
                    FilterDefinition<Entity.CrmTwoUpgradeThreeSetting> filter2 = new BsonDocumentFilterDefinition<Entity.CrmTwoUpgradeThreeSetting>(mallQuery);
                    filterList.Add(filter2);
                }

            }

            if (!string.IsNullOrWhiteSpace(crmType))
            {
                int myCrmType;
                if (int.TryParse(crmType, out myCrmType))
                {
                    filterList.Add(Filter.Eq(x => x.CRMType, myCrmType));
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

            if (!string.IsNullOrEmpty(subGroupIDName))
            {
                subGroupIDName = subGroupIDName.Replace("+", "\\+");

                long subGroupID;
                if (long.TryParse(subGroupIDName, out subGroupID))
                {
                    filterList.Add(Filter.Where(t => t.SubGroupName.Contains(subGroupIDName) || t.SubGroupID == subGroupID));
                }
                else
                {
                    filterList.Add(Filter.Where(t => t.SubGroupName.Contains(subGroupIDName)));
                }


            }

            if (!string.IsNullOrEmpty(groupIDName))
            {
                groupIDName = groupIDName.Replace("+", "\\+");

                long groupID;
                if (long.TryParse(groupIDName, out groupID))
                {
                    filterList.Add(Filter.Where(t => t.GroupName.Contains(groupIDName) || t.GroupID == groupID));
                }
                else
                {
                    filterList.Add(Filter.Where(t => t.GroupName.Contains(groupIDName)));
                }


            }
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
