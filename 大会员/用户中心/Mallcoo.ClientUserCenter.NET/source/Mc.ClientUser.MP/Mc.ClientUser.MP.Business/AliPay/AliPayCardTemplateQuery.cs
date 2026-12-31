using System;
using Mc.ClientUser.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Mc.Mall.Enum;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public static class AliPayCardTemplateQuery
    {
        public static bool IsValidVersion(string version) => string.IsNullOrEmpty(version)
            || version is "30" or "31" or "other";

        public static FilterDefinition<MemberCardConfigSNS> CreateFilter(long mallId, string version)
        {
            if (mallId <= 0) throw new ArgumentOutOfRangeException(nameof(mallId));
            if (!IsValidVersion(version)) throw new ArgumentOutOfRangeException(nameof(version));
            var filter = Builders<MemberCardConfigSNS>.Filter;
            var scope = filter.Eq(t => t.MallID, mallId) & filter.Eq(t => t.SNSType, SNSType.AliPay);
            return version switch
            {
                "30" => scope & new BsonDocument(nameof(MemberCardConfigSNS.CardVersion),
                    new BsonDocument("$in", new BsonArray { 0, 30, BsonNull.Value })),
                "31" => scope & filter.Eq(t => t.CardVersion, 31),
                "other" => scope & new BsonDocument(nameof(MemberCardConfigSNS.CardVersion),
                    new BsonDocument("$nin", new BsonArray { 0, 30, 31, BsonNull.Value })),
                _ => scope
            };
        }

        public static string VersionName(int version) => version switch
        {
            0 or 30 => "3.0",
            31 => "3.1",
            _ => $"未知（{version}）"
        };

        public static MemberCardConfigSNS ReadTemplate(BsonDocument document)
        {
            var record = (BsonDocument)document.DeepClone();
            if (record.GetValue(nameof(MemberCardConfigSNS.CardVersion), BsonNull.Value).IsBsonNull)
                record[nameof(MemberCardConfigSNS.CardVersion)] = 30;
            if (record.GetValue(nameof(MemberCardConfigSNS.IsDeleted), BsonNull.Value).IsBsonNull)
                record[nameof(MemberCardConfigSNS.IsDeleted)] = false;
            return BsonSerializer.Deserialize<MemberCardConfigSNS>(record);
        }
    }
}
