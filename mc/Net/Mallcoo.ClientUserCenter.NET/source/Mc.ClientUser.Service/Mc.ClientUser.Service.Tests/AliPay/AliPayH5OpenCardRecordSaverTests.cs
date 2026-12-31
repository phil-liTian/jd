using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Enum;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay
{
    public class AliPayH5OpenCardRecordSaverTests
    {
        private const long MallId = 10276;
        private const long UserId = 801;
        private const string BizCardNo = "208800000000000000001";
        private const string OpenId = "208800000000000000002";

        [Fact]
        public async Task Saves_real_card_no_after_H5_card_open()
        {
            var operations = new FakeOperations { Card = Card("MC10001") };

            var record = await AliPayH5OpenCardRecordSaver.SaveAsync(MallId, UserId, BizCardNo, OpenId, operations);

            Assert.NotNull(record);
            Assert.Equal(FakeOperations.RecordId, record.ID);
            Assert.Equal(MallId, record.MallID);
            Assert.Equal(UserId, record.UserID);
            Assert.Equal(BizCardNo, record.MsgID);
            Assert.Equal("MC10001", record.RefID);
            Assert.Equal(OpenId, record.OpenID);
            Assert.Equal(SNSType.AliPay, record.SNSType);
            Assert.Equal(Status.Normal, record.Status);
            Assert.Single(operations.Inserted);
        }

        [Fact]
        public async Task Saves_fake_card_no_when_local_card_no_is_not_ready()
        {
            var operations = new FakeOperations { Card = Card(string.Empty) };

            var record = await AliPayH5OpenCardRecordSaver.SaveAsync(MallId, UserId, BizCardNo, OpenId, operations);

            Assert.NotNull(record);
            Assert.True(AliPayOpenCardRules.IsFakeCardNo(record.RefID));
            Assert.Equal(BizCardNo, record.MsgID);
        }

        [Fact]
        public async Task Reuses_valid_existing_record_without_insert()
        {
            var existing = Record("MC10001");
            var operations = new FakeOperations { Existing = existing };

            var record = await AliPayH5OpenCardRecordSaver.SaveAsync(MallId, UserId, BizCardNo, OpenId, operations);

            Assert.Same(existing, record);
            Assert.Empty(operations.Inserted);
            Assert.Equal(0, operations.NextIdCount);
        }

        [Theory]
        [InlineData(999, "208800000000000000002", Status.Normal)]
        [InlineData(801, "other-open-id", Status.Normal)]
        [InlineData(801, "208800000000000000002", Status.Deleted)]
        public async Task Rejects_existing_record_with_mismatched_identity(long userId, string openId, Status status)
        {
            var existing = Record("MC10001");
            existing.UserID = userId;
            existing.OpenID = openId;
            existing.Status = status;
            var operations = new FakeOperations { Existing = existing };

            var record = await AliPayH5OpenCardRecordSaver.SaveAsync(MallId, UserId, BizCardNo, OpenId, operations);

            Assert.Null(record);
            Assert.Empty(operations.Inserted);
        }

        [Fact]
        public async Task Returns_null_when_record_save_fails()
        {
            var operations = new FakeOperations
            {
                Card = Card("MC10001"),
                InsertError = new InvalidOperationException("mongo unavailable")
            };

            var record = await AliPayH5OpenCardRecordSaver.SaveAsync(MallId, UserId, BizCardNo, OpenId, operations);

            Assert.Null(record);
        }

        private static MallCard Card(string cardNo)
            => new MallCard { MallID = MallId, UID = UserId, CardNo = cardNo, Status = Status.Normal, IsBindUser = true };

        private static MallCardDistributeRecord Record(string refId)
            => new MallCardDistributeRecord
            {
                ID = 108,
                MallID = MallId,
                UserID = UserId,
                MsgID = BizCardNo,
                RefID = refId,
                OpenID = OpenId,
                SNSType = SNSType.AliPay,
                Status = Status.Normal
            };

        private sealed class FakeOperations : IAliPayH5OpenCardRecordOperations
        {
            public const long RecordId = 901;

            public MallCardDistributeRecord Existing { get; set; }
            public MallCard Card { get; set; }
            public Exception InsertError { get; set; }
            public System.Collections.Generic.List<MallCardDistributeRecord> Inserted { get; } = new();
            public int NextIdCount { get; private set; }

            async Task<long> IAliPayH5OpenCardRecordOperations.NextRecordIdAsync()
            {
                NextIdCount++;
                await Task.CompletedTask;
                return RecordId;
            }

            Task<MallCardDistributeRecord> IAliPayH5OpenCardRecordOperations.LoadRecordAsync(long mallId, string msgId)
                => Task.FromResult(Existing);

            Task<MallCard> IAliPayH5OpenCardRecordOperations.LoadCardAsync(long mallId, long userId)
                => Task.FromResult(Card);

            async Task IAliPayH5OpenCardRecordOperations.InsertRecordAsync(MallCardDistributeRecord record)
            {
                if (InsertError != null) throw InsertError;
                Inserted.Add(record);
                await Task.CompletedTask;
            }
        }
    }
}
