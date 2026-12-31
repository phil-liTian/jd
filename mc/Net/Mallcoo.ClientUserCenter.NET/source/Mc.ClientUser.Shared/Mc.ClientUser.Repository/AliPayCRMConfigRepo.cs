using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mallcoo.BzLog;
using System.Linq.Expressions;
using MongoDB.Bson;
using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class AliPayCRMConfigRepo : ClientUserBase_OPLog_Repository_Mongo<AliPayCRMConfig, long>
    {
        public async Task<bool> SaveUploadedImagesAsync(AliPayCRMConfig expected, AliPayCRMConfig uploaded)
        {
            var filter = Builders<AliPayCRMConfig>.Filter;
            var result = await UpdateOneAsync(filter.And(
                filter.Eq(t => t.ID, expected.ID), filter.Eq(t => t.MallID, expected.MallID),
                expected.CardVersion == 0
                    ? filter.Or(filter.Eq(t => t.CardVersion, 0), filter.Exists(t => t.CardVersion, false))
                    : filter.Eq(t => t.CardVersion, expected.CardVersion),
                expected.UpgradeStatus == 0
                    ? filter.Or(filter.Eq(t => t.UpgradeStatus, 0), filter.Exists(t => t.UpgradeStatus, false))
                    : filter.Eq(t => t.UpgradeStatus, expected.UpgradeStatus),
                expected.UpgradeTaskID == 0
                    ? filter.Or(filter.Eq(t => t.UpgradeTaskID, 0), filter.Exists(t => t.UpgradeTaskID, false))
                    : filter.Eq(t => t.UpgradeTaskID, expected.UpgradeTaskID),
                expected.UpgradeLeaseVersion == 0
                    ? filter.Or(filter.Eq(t => t.UpgradeLeaseVersion, 0), filter.Exists(t => t.UpgradeLeaseVersion, false))
                    : filter.Eq(t => t.UpgradeLeaseVersion, expected.UpgradeLeaseVersion),
                filter.Eq(t => t.UpdateTime, expected.UpdateTime),
                filter.Eq(t => t.UploadedBackgroundImageId, expected.UploadedBackgroundImageId),
                filter.Eq(t => t.UploadedLogoImageId, expected.UploadedLogoImageId)),
                Builders<AliPayCRMConfig>.Update
                    .Set(t => t.UploadedBackgroundImageUrl, uploaded.UploadedBackgroundImageUrl)
                    .Set(t => t.UploadedBackgroundImageId, uploaded.UploadedBackgroundImageId)
                    .Set(t => t.UploadedBackgroundImageHash, uploaded.UploadedBackgroundImageHash)
                    .Set(t => t.UploadedBackgroundImageTime, uploaded.UploadedBackgroundImageTime)
                    .Set(t => t.UploadedLogoImageUrl, uploaded.UploadedLogoImageUrl)
                    .Set(t => t.UploadedLogoImageId, uploaded.UploadedLogoImageId)
                    .Set(t => t.UploadedLogoImageHash, uploaded.UploadedLogoImageHash)
                    .Set(t => t.UploadedLogoImageTime, uploaded.UploadedLogoImageTime)
                    .Set(t => t.UpdateTime, DateTime.Now));
            return result != null && result.MatchedCount > 0;
        }

        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.AliPay.AliPayCRMConfig", IDFieldType = IDFieldType.Long)]
        public override async Task UpdateAsync(Expression<Func<AliPayCRMConfig, bool>> filterExp, AliPayCRMConfig entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
    
}
