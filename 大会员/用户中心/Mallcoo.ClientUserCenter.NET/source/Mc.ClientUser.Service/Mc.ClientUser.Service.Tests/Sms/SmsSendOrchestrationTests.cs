using Mc.ClientUser.Business;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using StackExchange.Redis;
using Xunit;
using Xunit.Abstractions;

namespace Mc.ClientUser.Service.Tests.Sms
{
    /// <summary>
    /// SendSMSCode / VerSMSCode 编排（额度拦截在 SingleSend 之前；验码直接插库）。
    /// 默认跳过；SMSQUOTA_BENCH=1 启用。依赖测试环境 Redis + Mongo。
    /// </summary>
    [Collection("SmsQuotaBench")]
    [Trait("Category", "Bench")]
    public class SmsSendOrchestrationTests
    {
        private const long MallId = 12066;
        private const long OtherMallId = 12067;
        private const int WindowMax = 10;
        private const int FailMax = 5;

        private readonly ITestOutputHelper _output;

        public SmsSendOrchestrationTests(ITestOutputHelper output)
        {
            _output = output;
        }

        private static bool BenchEnabled =>
            string.Equals(Environment.GetEnvironmentVariable("SMSQUOTA_BENCH"), "1", StringComparison.Ordinal);

        private bool SkipIfDisabled()
        {
            if (BenchEnabled)
            {
                return false;
            }

            _output.WriteLine("skipped: set SMSQUOTA_BENCH=1 to run");
            return true;
        }

        private static void UseProdLikeConfig() => SmsQuotaTestConfig.Load("appsettings.SmsQuota.json");
        private static void UseDayMax3Config() => SmsQuotaTestConfig.Load("appsettings.SmsQuota.DayMax3.json");

        private static SMSVCodeRepo SmsRepo => RepositoryContainer.Resolve<SMSVCodeRepo>();
        private static SmsSendDayQuotaRepo DayRepo => RepositoryContainer.Resolve<SmsSendDayQuotaRepo>();

        [Fact]
        public async Task Send_WindowExceeded_ReturnsTooFrequent()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            var dayBefore = await GetDayCountAsync(MallId, mobile);

            for (var i = 0; i < WindowMax; i++)
            {
                Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile));
            }

            var res = await SMSService.SendSMSCode(new SendSMSCodeRequest
            {
                MallID = MallId,
                Mobile = mobile,
                SMSType = SMSType.Login
            });

            Assert.Equal(SMSCodeEnum.VCodeSendTooFrequent.GetValue(), res.Code);
            Assert.Equal(SMSCodeEnum.VCodeSendTooFrequent.GetDesc(), res.Message);
            Assert.Equal(dayBefore, await GetDayCountAsync(MallId, mobile));
        }

        [Fact]
        public async Task Send_DayExceeded_ReturnsDailyLimit_AndReleasesWin()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseDayMax3Config();
            var mobile = NewMobile();
            try
            {
                for (var i = 0; i < 3; i++)
                {
                    Assert.True(await SmsSendDayQuotaBusiness.TryAcquireAsync(MallId, mobile));
                }

                Assert.Equal(0, await GetWinCountAsync(MallId, mobile));

                var res = await SMSService.SendSMSCode(new SendSMSCodeRequest
                {
                    MallID = MallId,
                    Mobile = mobile,
                    SMSType = SMSType.Login
                });

                Assert.Equal(SMSCodeEnum.VCodeSendDailyLimit.GetValue(), res.Code);
                Assert.Equal(SMSCodeEnum.VCodeSendDailyLimit.GetDesc(), res.Message);
                Assert.Equal(0, await GetWinCountAsync(MallId, mobile));
                Assert.Equal(3, await GetDayCountAsync(MallId, mobile));
            }
            finally
            {
                UseProdLikeConfig();
            }
        }

        [Fact]
        public async Task Send_Within60s_ReturnsCooldown()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            var id = await InsertVCodeAsync(MallId, mobile, SMSType.Login, "1234");

            try
            {
                var res = await SMSService.SendSMSCode(new SendSMSCodeRequest
                {
                    MallID = MallId,
                    Mobile = mobile,
                    SMSType = SMSType.Login
                });

                Assert.Equal(SMSCodeEnum.VCodeSendCooldown.GetValue(), res.Code);
                Assert.Equal(SMSCodeEnum.VCodeSendCooldown.GetDesc(), res.Message);
                Assert.Equal(0, await GetWinCountAsync(MallId, mobile));
            }
            finally
            {
                await SoftDeleteVCodeAsync(id);
            }
        }

        [Fact]
        public async Task Send_Cooldown_IsPerSmsType_WindowIsShared()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            var id = await InsertVCodeAsync(MallId, mobile, SMSType.Register, "1234");

            try
            {
                var cooldown = await SMSService.SendSMSCode(new SendSMSCodeRequest
                {
                    MallID = MallId,
                    Mobile = mobile,
                    SMSType = SMSType.Register
                });
                Assert.Equal(SMSCodeEnum.VCodeSendCooldown.GetValue(), cooldown.Code);

                for (var i = 0; i < WindowMax; i++)
                {
                    Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile));
                }

                // Login 不受 Register 的 60s 限制，但仍共享跨用途短窗
                var windowHit = await SMSService.SendSMSCode(new SendSMSCodeRequest
                {
                    MallID = MallId,
                    Mobile = mobile,
                    SMSType = SMSType.Login
                });
                Assert.Equal(SMSCodeEnum.VCodeSendTooFrequent.GetValue(), windowHit.Code);
            }
            finally
            {
                await SoftDeleteVCodeAsync(id);
            }
        }

        [Fact]
        public async Task Quota_MallIsolation_WindowIndependent()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();

            for (var i = 0; i < WindowMax; i++)
            {
                Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile));
            }

            Assert.False(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile));
            Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(OtherMallId, mobile));
        }

        [Fact]
        public async Task Send_VerifyLocked_ReturnsExceed_AndResendDoesNotClear()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();

            for (var i = 0; i < FailMax; i++)
            {
                await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, (int)SMSType.Login);
            }

            Assert.True(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, (int)SMSType.Login));

            var first = await SMSService.SendSMSCode(new SendSMSCodeRequest
            {
                MallID = MallId,
                Mobile = mobile,
                SMSType = SMSType.Login
            });
            Assert.Equal(SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue(), first.Code);

            var second = await SMSService.SendSMSCode(new SendSMSCodeRequest
            {
                MallID = MallId,
                Mobile = mobile,
                SMSType = SMSType.Login
            });
            Assert.Equal(SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue(), second.Code);
            Assert.True(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, (int)SMSType.Login));
            Assert.Equal(0, await GetWinCountAsync(MallId, mobile));
        }

        [Fact]
        public async Task Ver_WrongCode_LocksAfterFailMax()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            var id = await InsertVCodeAsync(MallId, mobile, SMSType.Login, "1234");

            try
            {
                VerSMSCodeResponse last = null;
                for (var i = 0; i < FailMax; i++)
                {
                    last = await SMSService.VerSMSCode(new VerSMSCodeRequest
                    {
                        MallID = MallId,
                        Mobile = mobile,
                        SMSType = SMSType.Login,
                        VCode = "0000"
                    });
                }

                Assert.NotNull(last);
                Assert.Equal(SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue(), last.Code);
                Assert.True(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, (int)SMSType.Login));

                var sendBlocked = await SMSService.SendSMSCode(new SendSMSCodeRequest
                {
                    MallID = MallId,
                    Mobile = mobile,
                    SMSType = SMSType.Login
                });
                Assert.Equal(SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue(), sendBlocked.Code);
            }
            finally
            {
                await SoftDeleteVCodeAsync(id);
            }
        }

        [Fact]
        public async Task Ver_CorrectCode_ClearsFailLock()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            const string code = "5678";
            var id = await InsertVCodeAsync(MallId, mobile, SMSType.Login, code);

            try
            {
                var stored = await SmsRepo.GetAsync(
                    t => t.ID == id,
                    readPreference: MongoDB.Driver.ReadPreference.Primary);
                Assert.NotNull(stored);
                Assert.Equal(code, stored.VCode);
                Assert.True(stored.ExpiredTime > DateTime.Now, $"ExpiredTime={stored.ExpiredTime:O}");

                for (var i = 0; i < FailMax - 1; i++)
                {
                    await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, (int)SMSType.Login);
                }

                Assert.False(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, (int)SMSType.Login));

                var res = await SMSService.VerSMSCode(new VerSMSCodeRequest
                {
                    MallID = MallId,
                    Mobile = mobile,
                    SMSType = SMSType.Login,
                    VCode = code
                });

                // 现网成功路径不显式赋 Code（默认 0；注意 CodeEnum.Fail=0 / Success=1）
                Assert.True(
                    res.Code != SMSCodeEnum.VCodeIsNullOrExpried.GetValue()
                    && res.Code != SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue(),
                    $"verify should succeed, got Code={res.Code} Message={res.Message}");
                Assert.False(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, (int)SMSType.Login));
            }
            finally
            {
                await SoftDeleteVCodeAsync(id);
            }
        }

        [Fact]
        public async Task ReleaseSend_AfterAcquire_DecrementsWin()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();

            Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile));
            Assert.Equal(1, await GetWinCountAsync(MallId, mobile));

            await SmsQuotaCache.Instance.ReleaseSendAsync(MallId, mobile);
            Assert.Equal(0, await GetWinCountAsync(MallId, mobile));
        }

        private static async Task<long> InsertVCodeAsync(long mallId, string mobile, SMSType smsType, string vcode)
        {
            var doc = new SMSVCode
            {
                MallID = mallId,
                Mobile = mobile,
                SMSType = smsType,
                VCode = vcode,
                Content = "test",
                SendResult = "test-insert",
                CheckNumber = 0,
                ExpiredTime = DateTime.Now.AddMinutes(30)
            };
            await SmsRepo.InsertAsync(doc, MongoDB.Driver.WriteConcern.Acknowledged);

            // VerSMSCode 用 PrimaryPreferred；插入后按同条件 Primary 确认可见，避免偶发读延迟
            SMSVCode loaded = null;
            for (var i = 0; i < 10; i++)
            {
                loaded = await SmsRepo.GetAsync(
                    t => t.MallID == mallId && t.Mobile == mobile && t.SMSType == smsType
                         && t.ExpiredTime > DateTime.Now && t.Status == Mall.Enum.Status.Normal,
                    sortExp: t => t.CreateTime,
                    sortType: MallCoo.Framework.MongoDB.SortType.Descending,
                    readPreference: MongoDB.Driver.ReadPreference.Primary);
                if (loaded != null && loaded.VCode == vcode)
                {
                    break;
                }

                await Task.Delay(50);
            }

            Assert.NotNull(loaded);
            return doc.ID;
        }

        private static Task SoftDeleteVCodeAsync(long id) =>
            SmsRepo.FindOneAndUpdateAsync(
                t => t.ID == id,
                SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));

        private static async Task<int> GetDayCountAsync(long mallId, string mobile)
        {
            var now = DateTime.Now;
            var day = now.Year * 10000 + now.Month * 100 + now.Day;
            var id = $"{mallId}:{mobile}:{day}";
            var doc = await DayRepo.GetAsync(x => x.ID == id);
            return doc?.Count ?? 0;
        }

        private static async Task<long> GetWinCountAsync(long mallId, string mobile)
        {
            var db = new CacheBase().Database;
            var v = await db.StringGetAsync((RedisKey)$"user:sms:quota:win:{mallId}:{mobile}");
            return v.HasValue ? (long)v : 0L;
        }

        private static string NewMobile()
        {
            return string.Create(11, Random.Shared, (span, rng) =>
            {
                span[0] = '1';
                span[1] = (char)('3' + rng.Next(0, 7));
                for (var i = 2; i < 11; i++)
                {
                    span[i] = (char)('0' + rng.Next(0, 10));
                }
            });
        }
    }
}
