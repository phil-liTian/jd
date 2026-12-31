using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public interface IAliPayH5OpenCardRecordOperations
    {
        Task<MallCardDistributeRecord> LoadRecordAsync(long mallId, string msgId);
        Task<MallCard> LoadCardAsync(long mallId, long userId);
        Task<long> NextRecordIdAsync();
        Task InsertRecordAsync(MallCardDistributeRecord record);
    }

    public sealed class AliPayH5OpenCardRecordOperations : IAliPayH5OpenCardRecordOperations
    {
        public Task<MallCardDistributeRecord> LoadRecordAsync(long mallId, string msgId)
            => RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetByMsgAsync(mallId, SNSType.AliPay, msgId);

        public Task<MallCard> LoadCardAsync(long mallId, long userId)
            => RepositoryContainer.Resolve<MallCardRepo>().GetAsync(t => t.MallID == mallId && t.UID == userId
                && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.Primary);

        public Task<long> NextRecordIdAsync()
            => RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().CreateIncIDAsync();

        public async Task InsertRecordAsync(MallCardDistributeRecord record)
            => await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().InsertAsync(record,
                writeConcern: WriteConcern.Acknowledged);
    }

    public static class AliPayH5OpenCardRecordSaver
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public static async Task<MallCardDistributeRecord> SaveAsync(long mallId, long userId, string bizCardNo,
            string openId, IAliPayH5OpenCardRecordOperations operations = null)
        {
            operations ??= new AliPayH5OpenCardRecordOperations();
            if (mallId <= 0 || userId <= 0 || string.IsNullOrWhiteSpace(bizCardNo))
                return null;

            var existing = await operations.LoadRecordAsync(mallId, bizCardNo);
            if (existing != null)
                return IsValidRecord(existing, mallId, userId, openId) ? existing : null;

            var card = await operations.LoadCardAsync(mallId, userId);
            var recordId = await operations.NextRecordIdAsync();
            var externalCardNo = string.IsNullOrWhiteSpace(card?.CardNo)
                ? AliPayOpenCardRules.BuildFakeCardNo(recordId, DateTime.Now)
                : card.CardNo;
            var record = new MallCardDistributeRecord
            {
                ID = recordId,
                MallID = mallId,
                UserID = userId,
                MsgID = bizCardNo,
                RefID = externalCardNo,
                OpenID = openId,
                SNSType = SNSType.AliPay,
                IsNewMember = false
            };
            try
            {
                await operations.InsertRecordAsync(record);
                return record;
            }
            catch (MongoWriteException ex) when (ex.WriteError != null && ex.WriteError.Code == 11000)
            {
                existing = await operations.LoadRecordAsync(mallId, bizCardNo);
                if (existing != null && IsValidRecord(existing, mallId, userId, openId))
                    return existing;
                Logger.Error(ex, $"支付宝3.1 H5开卡幂等记录冲突且不可用 MallID={mallId}, UserID={userId}, BizCardNo={bizCardNo}");
                return null;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"支付宝3.1 H5开卡幂等记录保存失败 MallID={mallId}, UserID={userId}, BizCardNo={bizCardNo}");
                return null;
            }
        }

        private static bool IsValidRecord(MallCardDistributeRecord record, long mallId, long userId, string openId)
        {
            var valid = record.MallID == mallId && record.UserID == userId
                && record.SNSType == SNSType.AliPay && record.Status == Status.Normal
                && (string.IsNullOrWhiteSpace(openId) || record.OpenID == openId);
            if (!valid)
            {
                Logger.Error($"支付宝3.1 H5开卡幂等记录身份不匹配 MallID={mallId}, UserID={userId}, RecordID={record.ID}, RecordUserID={record.UserID}, RecordOpenID={record.OpenID}");
            }
            return valid;
        }
    }
}
