using System;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.SNS;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class AutoIntegralAuthSNSRepo : ClientUserBaseRepository_Mongo<AutoIntegralAuthSNS, long>, IAutoIntegralAuthSNSRepo
    {
        public async Task<long> CreateAsync(AutoIntegralAuthSNS entity)
        {
            await InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
            return entity.ID;
        }

        public async Task<bool> ExistsAsync(long mallID, string appID, string openID, SNSType snsType, Status status = Status.Normal)
        {
            return await ExistsAsync
            (
                x => x.MallID == mallID
                     && x.SNSType == snsType
                     && x.OpenID == openID
                     && x.AppID == appID
                     && x.Status == status
                , readPreference: ReadPreference.PrimaryPreferred
            );
        }

        public async Task CancelAsync(long mallID, string openID, string appID, SNSType snsType)
        {
            await UpdateOneAsync(x => x.MallID == mallID && x.OpenID == openID && x.AppID == appID && x.SNSType == snsType,
                Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
        }
    }
}