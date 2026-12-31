using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.Entity;
using Mc.Gift.Repository;
using Newtonsoft.Json;
using NLog;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class GiftRiskControlService
    {
        private const int RiskHoldCode = 414;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly GiftRiskRuleRepo rules;
        private readonly GiftRiskRecordRepo records;
        private readonly RiskCenterClient riskClient;
        private readonly GiftRiskReportService reports;
        private readonly SlideCaptchaClient slideCaptchaClient;
        public GiftRiskControlService(GiftRiskRuleRepo rules, GiftRiskRecordRepo records, RiskCenterClient riskClient, GiftRiskReportService reports, SlideCaptchaClient slideCaptchaClient)
        {
            this.rules = rules;
            this.records = records;
            this.riskClient = riskClient;
            this.reports = reports;
            this.slideCaptchaClient = slideCaptchaClient;
        }

        public async Task<(GiftRiskRecord Record, ExchangeResponse Response)> EvaluateAsync(ExchangeRequest request, GiftInfo gift, string mobile, DateTime firstRequestTime)
        {
            var rule = await rules.MatchAsync(request.MallID, request.GID, firstRequestTime);
            if (rule == null)
            {
                Log.Debug("未命中风控规则 mallID={0} giftID={1}", request.MallID, request.GID);
                return (null, null);
            }

            if (string.IsNullOrWhiteSpace(request.BlackBox))
            {
                Log.Warn("风控凭证缺失 mallID={0} giftID={1}", request.MallID, request.GID);
                return (null, new ExchangeResponse { Code = 0, Message = "请重新获取风控凭证后提交" });
            }

            var record = new GiftRiskRecord
            {
                ID = "gift" + Guid.NewGuid().ToString("N"),
                MallID = request.MallID,
                UID = request.UID,
                Mobile = mobile,
                GiftID = request.GID,
                GiftName = gift.Name,
                Count = request.Count,
                GiftPayType = (int)gift.PayType,
                FirstRequestTime = firstRequestTime,
                QueryTime = DateTime.Now,
                RuleID = rule.ID,
                RuleLevels = rule.Levels.Select(x => new GiftRiskRuleLevel { RiskLevel = x.RiskLevel, DisposalType = x.DisposalType, BlockMessage = x.BlockMessage }).ToList(),
                LossAmount = rule.Gifts.First(x => x.GiftID == request.GID).LossAmount
            };
            try
            {
                await records.CreateAsync(record);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "首次风控事件保存失败 eventID={0} mallID={1}", record.ID, record.MallID);
                return (null, new ExchangeResponse { Code = 0, Message = "系统繁忙，请稍后重试" });
            }

            Log.Info("风控事件创建 eventID={0} ruleID={1} mallID={2}", record.ID, record.RuleID, record.MallID);
            try
            {
                await riskClient.QueryAsync(CreateQuery(request, gift, record), record);
            }
            catch (Exception ex)
            {
                // Invalid query values follow the same level-1 policy as an unavailable query.
                record.RiskLevel = 1;
                Log.Error(ex, "风控查询参数不可用 eventID={0}", record.ID);
            }

            var level = record.RuleLevels.Single(x => x.RiskLevel == record.RiskLevel);
            record.DisposalType = level.DisposalType;
            record.DisposalMethod = GetDisposalMethod(level.DisposalType);
            record.BlockMessage = level.DisposalType == "BLOCKED" ? level.BlockMessage : null;
            record.DisposalTime = DateTime.Now;
            record.BlockedLossAmount = level.DisposalType == "BLOCKED" ? record.LossAmount * record.Count : 0;
            await SaveDisposalAsync(record);
            reports.Publish(record);
            return (record, record.DisposalType == "ALLOWED" ? null : Hold(record));
        }

        public async Task<GiftRiskRecord> GetVerificationEventAsync(ExchangeRequest request)
        {
            var record = await records.GetEventAsync(request.RiskEventID, request.MallID, request.UID);
            if (record == null || record.DisposalType != "VERIFY")
            {
                Log.Warn("风控核验事件无效 eventID={0} mallID={1} uid={2}", request.RiskEventID, request.MallID, request.UID);
                throw new ArgumentException("风控事件无效，请重新提交");
            }

            return record;
        }

        public async Task<ExchangeResponse> SubmitVerificationResultAsync(GiftRiskRecord record, VerifySlideTokenCRequest request)
        {
            if (request == null)
            {
                return Hold(record, "请完成验证后提交");
            }

            var result = await slideCaptchaClient.VerifyAsync(request, record.ID);
            if (result == null)
            {
                return Hold(record, "验证服务暂不可用，请稍后重试");
            }

            record.VerifyResult = result;
            record.DisposalTime = DateTime.Now;
            record.BlockedLossAmount = result == "FAIL" ? record.LossAmount * record.Count : 0;
            await SaveDisposalAsync(record);
            reports.Publish(record);
            return result == "PASS" ? null : Hold(record);
        }

        private async Task SaveDisposalAsync(GiftRiskRecord record)
        {
            try
            {
                await records.SaveDisposalAsync(record);
                Log.Info("风控处置 eventID={0} level={1} disposal={2} verifyResult={3}", record.ID, record.RiskLevel, record.DisposalType, record.VerifyResult);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "风控处置保存失败 eventID={0}", record.ID);
                throw;
            }
        }

        internal static RiskQueryRequest CreateQuery(ExchangeRequest request, GiftInfo gift, GiftRiskRecord record)
        {
            var time = record.FirstRequestTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return new RiskQueryRequest
            {
                ProjectID = record.MallID.ToString(CultureInfo.InvariantCulture),
                UserID = record.UID.ToString(CultureInfo.InvariantCulture),
                Phone = record.Mobile,
                BusinessID = record.ID,
                OrderID = record.ID,
                EventTime = time,
                OrderTime = time,
                MerchandiseInfo = JsonConvert.SerializeObject(new { giftId = record.GiftID, giftName = record.GiftName, count = record.Count }),
                OrderAmount = decimal.ToInt64(decimal.Round((decimal)(gift.MarketPrice ?? 0) * record.Count * 100, 0, MidpointRounding.AwayFromZero)),
                BlackBox = request.BlackBox,
                BehaviorToken = string.IsNullOrWhiteSpace(request.BehaviorToken) ? null : request.BehaviorToken,
                IP = request.IP
            };
        }

        public static void AttachResponse(ExchangeResponse response, GiftRiskRecord record)
        {
            if (record == null)
            {
                return;
            }

            response.RiskEventID = record.ID;
            response.RiskDisposalType = record.DisposalType;
            response.RiskVerifyResult = record.VerifyResult;
        }

        private static ExchangeResponse Hold(GiftRiskRecord record, string message = null)
        {
            var response = new ExchangeResponse
            {
                Code = RiskHoldCode,
                Message = message ?? (record.DisposalType == "BLOCKED" ? record.BlockMessage : record.VerifyResult == "FAIL" ? "验证未通过，请重试" : "请完成验证后提交")
            };
            AttachResponse(response, record);
            return response;
        }

        private static string GetDisposalMethod(string type)
        {
            switch (type)
            {
                case "ALLOWED":
                    return "允许提交";
                case "VERIFY":
                    return "行为验证（简单图形）";
                case "BLOCKED":
                    return "拦截提交";
                default:
                    throw new ArgumentException("处置类别无效");
            }
        }
    }
}
