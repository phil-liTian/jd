using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SNS用户
    /// </summary>
    public class UserSNSInfoRepo : ClientUserBaseRepository_Mongo<UserSNSInfo, long>
    {
        public async Task<UserSNSInfo> GetAsync(string oauthId, SNSType snsType, long mallId)
        {
            return await base.GetAsync(x => x.OauthID == oauthId && x.SNSEnum == snsType && x.MallID == mallId && x.Status == Status.Normal);
        }
        public async Task<List<UserSNSInfo>> GetBatchList(List<long> userIDList, long mallId,SNSType? snsType,Status? status)
        {
            List<FilterDefinition<UserSNSInfo>> filterList = new List<FilterDefinition<UserSNSInfo>>();
            filterList.Add(Filter.Eq(t => t.MallID, mallId));
            if (userIDList != null && userIDList.Count > 0)
            {
                filterList.Add(Filter.In(t => t.UserID, userIDList));
            }
            if (snsType.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.SNSEnum, snsType.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            var filter = Filter.And(filterList);
            var projection = Projection.Include(t => t.MallID).Include(t => t.UserID).Include(t => t.OauthID).Include(t => t.APPID).Include(t => t.SNSEnum);
            var list = await GetListAsync(filter);
            return list.ToList();
        }
        public async Task<List<UserSNSInfo>> GetBatchByMallIDList(List<long> mallIDList,long uid, SNSType? snsType, Status? status)
        {
            List<FilterDefinition<UserSNSInfo>> filterList = new List<FilterDefinition<UserSNSInfo>>();
            filterList.Add(Filter.Eq(t => t.UserID, uid));
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(t => t.MallID, mallIDList));
            }
            if (snsType.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.SNSEnum, snsType.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            var filter = Filter.And(filterList);
            var projection = Projection.Include(t => t.MallID).Include(t => t.UserID).Include(t => t.OauthID).Include(t => t.APPID).Include(t => t.SNSEnum);
            var list = await GetListAsync(filter);
            return list.ToList();
        }
    }
}
