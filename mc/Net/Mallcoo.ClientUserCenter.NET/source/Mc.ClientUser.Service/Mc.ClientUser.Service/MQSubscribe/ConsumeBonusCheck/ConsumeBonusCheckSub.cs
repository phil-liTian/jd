using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Entity.Receipt;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Enum;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.ConsumeBonusCheck
{
    /// <summary>
    /// 消费积分核查 MQ 常驻消费者
    /// </summary>
    public class ConsumeBonusCheckSub
    {
        #region 仓储
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        private static ConsumeBonusCheckRecordRepo consumeBonusCheckRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBonusCheckRecordRepo>();
            }
        }
        private static AdvanceConfigRepo advanceConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdvanceConfigRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static ShopReceiptTemplateRepo shopReceiptTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopReceiptTemplateRepo>();
            }
        }
        #endregion

        // AdvanceConfig.ConsumeBonusCheckEnabled 缓存（60s绝对过期）
        private static readonly MemoryCache _settingCache = new MemoryCache(new MemoryCacheOptions());

        private static async Task<bool> CheckEnabled(long mallID)
        {
            var cacheKey = "AdvanceConfig_ConsumeBonusCheck_" + mallID;
            if (_settingCache.TryGetValue(cacheKey, out bool enabled))
            {
                return enabled;
            }
            var cfg = await advanceConfigRepo.GetAsync(t => t.MallID == mallID);
            enabled = cfg != null && cfg.ConsumeBonusCheckEnabled;
            _settingCache.Set(cacheKey, enabled, new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromSeconds(60)));
            return enabled;
        }

        public static void Sub()
        {
            // 进核查订消费积分事件（量小于积分变更）；退货/作废仍走原 topic
            MQClient.Instance.Subscribe<MQConsumeBonus>("uc.check.consumebonus", "user", "user.consumebonus", OnConsumeBonus);
            MQClientTopic.Instance.mqClientTopic.Subscribe("uc.check.returnbonushistory", "usertopic", "usertopic.returnbonushistory.*", OnReturnBonusHistory);
            MQClientTopic.Instance.mqClientTopic.Subscribe("uc.check.bonusinvalid", "usertopic", "usertopic.bonusinvalid.*", OnBonusInvalid);
        }

        private static bool OnConsumeBonus(MQConsumeBonus mq)
        {
            try
            {
                if (mq == null || mq.MallID == 0 || string.IsNullOrEmpty(mq.TradeID))
                {
                    return true;
                }
                if (!CheckEnabled(mq.MallID).Result)
                {
                    return true;
                }
                if (!IsCheckOrigin(mq.ConsBonusOrigin))
                {
                    return true;
                }
                return HandleConsumeBonus(mq).Result;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, JsonConvert.SerializeObject(mq));
                return true;
            }
        }

        /// <summary>
        /// 查到流水则直接落完整核查单；两次仍没有则落「数据补全中」并投 TSP（延迟 1s）。
        /// 投递失败返回 false，交给 MQ 重投后再投一次；TSP 自身重试由调度配置，这里不循环。
        /// </summary>
        private static async Task<bool> HandleConsumeBonus(MQConsumeBonus mq)
        {
            var existing = await consumeBonusCheckRecordRepo.GetAsync(
                t => t.MallID == mq.MallID && t.TradeID == mq.TradeID,
                readPreference: ReadPreference.PrimaryPreferred);
            if (existing != null && existing.CheckStatus != ConsumeBonusCheckStatus.Filling)
            {
                return true;
            }

            var cbh = await FindCbhTwiceAsync(mq.MallID, mq.TradeID);
            if (cbh != null)
            {
                if (!IsCheckOrigin(cbh.ConsBonusOrigin))
                {
                    if (existing != null && existing.CheckStatus == ConsumeBonusCheckStatus.Filling)
                    {
                        await consumeBonusCheckRecordRepo.DeleteOneAsync(
                            t => t.ID == existing.ID && t.CheckStatus == ConsumeBonusCheckStatus.Filling);
                    }
                    return true;
                }
                if (existing != null)
                {
                    var filled = await FillAsync(existing.ID);
                    return filled.Code == 1;
                }
                var duplicated = await consumeBonusCheckRecordRepo.GetAsync(
                    t => t.MallID == mq.MallID && t.ConsBonusHistoryID == cbh.ID,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (duplicated != null)
                {
                    return true;
                }
                var record = BuildFromHistory(cbh);
                await EnrichFromSourceAsync(record, cbh);
                ApplyTerminal(record, cbh);
                try
                {
                    await consumeBonusCheckRecordRepo.InsertAsync(record);
                }
                catch (Exception ex)
                {
                    var dup = await consumeBonusCheckRecordRepo.GetAsync(
                        t => t.MallID == mq.MallID && t.ConsBonusHistoryID == cbh.ID,
                        readPreference: ReadPreference.PrimaryPreferred);
                    if (dup != null)
                    {
                        return true;
                    }
                    Loger.GetInstance.LogInfo($"ConsumeBonusCheck 写入核查单失败 MallID:{mq.MallID} TradeID:{mq.TradeID} {ex.Message}");
                    return false;
                }
                return true;
            }

            if (existing == null)
            {
                existing = new ConsumeBonusCheckRecord
                {
                    MallID = mq.MallID,
                    ConsBonusHistoryID = 0,
                    TradeID = mq.TradeID,
                    TradeNo = mq.TradeNo,
                    TradeSerialNo = mq.TradeSerialNo,
                    UserID = mq.UserID,
                    CardNo = mq.CardNo,
                    Mobile = mq.Mobile,
                    ShopID = mq.ShopID,
                    ShopName = mq.ShopName,
                    ShopCode = mq.ShopCode,
                    Amount = mq.Amount,
                    Bonus = mq.Bonus,
                    ConsBonusOrigin = mq.ConsBonusOrigin,
                    TradeTime = mq.TradeTime,
                    RecordCreateTime = mq.CreateTime == default(DateTime) ? (DateTime?)null : mq.CreateTime,
                    RecordUser = mq.Creator,
                    TicketPhotoList = mq.ConsumePhotoList ?? new List<string>(),
                    Creator = "MQ",
                    CheckStatus = ConsumeBonusCheckStatus.Filling,
                };
                try
                {
                    await consumeBonusCheckRecordRepo.InsertAsync(existing);
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo($"ConsumeBonusCheck 写入补全单失败 MallID:{mq.MallID} TradeID:{mq.TradeID} {ex.Message}");
                    existing = await consumeBonusCheckRecordRepo.GetAsync(
                        t => t.MallID == mq.MallID && t.TradeID == mq.TradeID,
                        readPreference: ReadPreference.PrimaryPreferred);
                    if (existing == null)
                    {
                        return false;
                    }
                }
            }
            if (existing.CheckStatus != ConsumeBonusCheckStatus.Filling)
            {
                return true;
            }
            if (existing.ID <= 0)
            {
                Loger.GetInstance.LogInfo($"ConsumeBonusCheck 补全单未取到主键 MallID:{mq.MallID} TradeID:{mq.TradeID}");
                return false;
            }
            return SendFillTask(existing);
        }

        /// <summary>
        /// TSP /ConsumeBonusCheck/Dequeue。Code=1 结束任务；否则由 TSP 按配置重试。
        /// </summary>
        public static async Task<ResponseModel> FillAsync(long id)
        {
            var response = new ResponseModel();
            var record = await consumeBonusCheckRecordRepo.GetAsync(t => t.ID == id, readPreference: ReadPreference.PrimaryPreferred);
            if (record == null || record.CheckStatus != ConsumeBonusCheckStatus.Filling)
            {
                response.Code = 1;
                response.Message = "无需补全";
                return response;
            }
            var cbh = await FindCbhAsync(record.MallID, record.TradeID);
            if (cbh == null)
            {
                response.Code = 0;
                response.Message = $"ConsBonusHistory未落库 MallID:{record.MallID} TradeID:{record.TradeID}";
                return response;
            }
            if (!IsCheckOrigin(cbh.ConsBonusOrigin))
            {
                await consumeBonusCheckRecordRepo.DeleteOneAsync(t => t.ID == record.ID && t.CheckStatus == ConsumeBonusCheckStatus.Filling);
                response.Code = 1;
                response.Message = "来源不在核查范围，已删除补全单";
                return response;
            }

            var duplicated = await consumeBonusCheckRecordRepo.GetAsync(
                t => t.MallID == record.MallID && t.ConsBonusHistoryID == cbh.ID && t.ID != record.ID,
                readPreference: ReadPreference.PrimaryPreferred);
            if (duplicated != null)
            {
                await consumeBonusCheckRecordRepo.DeleteOneAsync(t => t.ID == record.ID && t.CheckStatus == ConsumeBonusCheckStatus.Filling);
                response.Code = 1;
                response.Message = "已有核查单，删除补全单";
                return response;
            }

            CopyFromHistory(record, cbh);
            await EnrichFromSourceAsync(record, cbh);
            ApplyTerminal(record, cbh);
            var now = DateTime.Now;
            var updated = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.ID == record.ID && t.CheckStatus == ConsumeBonusCheckStatus.Filling,
                ConsumeBonusCheckRecordRepo.Update
                    .Set(t => t.ConsBonusHistoryID, record.ConsBonusHistoryID)
                    .Set(t => t.TradeNo, record.TradeNo)
                    .Set(t => t.TradeSerialNo, record.TradeSerialNo)
                    .Set(t => t.UserID, record.UserID)
                    .Set(t => t.CardNo, record.CardNo)
                    .Set(t => t.Mobile, record.Mobile)
                    .Set(t => t.ShopID, record.ShopID)
                    .Set(t => t.ShopName, record.ShopName)
                    .Set(t => t.ShopCode, record.ShopCode)
                    .Set(t => t.Amount, record.Amount)
                    .Set(t => t.Bonus, record.Bonus)
                    .Set(t => t.ConsBonusOrigin, record.ConsBonusOrigin)
                    .Set(t => t.TradeTime, record.TradeTime)
                    .Set(t => t.RecordCreateTime, record.RecordCreateTime)
                    .Set(t => t.RecordUser, record.RecordUser)
                    .Set(t => t.TicketPhotoList, record.TicketPhotoList)
                    .Set(t => t.SourceRefID, record.SourceRefID)
                    .Set(t => t.SourceTicketID, record.SourceTicketID)
                    .Set(t => t.InnerTemplatePhoto, record.InnerTemplatePhoto)
                    .Set(t => t.InnerRemark, record.InnerRemark)
                    .Set(t => t.IsMallReceiptSnapshot, record.IsMallReceiptSnapshot)
                    .Set(t => t.CheckStatus, record.CheckStatus)
                    .Set(t => t.HandleType, record.HandleType)
                    .Set(t => t.HandleTime, record.HandleTime)
                    .Set(t => t.UpdateTime, now));
            response.Code = 1;
            response.Message = updated == null ? "补全单状态已变化" : "补全完成";
            return response;
        }

        private static bool SendFillTask(ConsumeBonusCheckRecord record)
        {
            var request = new StagingRequestInt64
            {
                Data = record.ID,
                Suffix = "ConsumeBonusCheck_Fill",
                MallID = record.MallID,
                RouteUrl = "/ConsumeBonusCheck/Dequeue",
                UniqueID = "ConsumeBonusCheck_Fill_" + record.ID
            };
            request.WithDelay(DateTime.Now.AddSeconds(1));
            try
            {
                var result = StagingServiceFactory.Instance.SendAsync(request).Result;
                if (result == null || result.IsFailed())
                {
                    Loger.GetInstance.LogInfo($"ConsumeBonusCheck 投递补全任务失败 MallID:{record.MallID} ID:{record.ID}");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo($"ConsumeBonusCheck 投递补全任务异常 MallID:{record.MallID} ID:{record.ID} {ex.Message}");
                return false;
            }
        }

        private static bool IsCheckOrigin(ConsBonusOrigin origin)
        {
            return origin == ConsBonusOrigin.CRMRecord
                || origin == ConsBonusOrigin.PhotoBonus
                || origin == ConsBonusOrigin.CRM;
        }

        private static async Task<ConsBonusHistory> FindCbhAsync(long mallID, string tradeID)
        {
            return await consBonusHistoryRepo.GetAsync(
                t => t.MallID == mallID && t.TradeID == tradeID,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        private static async Task<ConsBonusHistory> FindCbhTwiceAsync(long mallID, string tradeID)
        {
            var cbh = await FindCbhAsync(mallID, tradeID);
            if (cbh != null)
            {
                return cbh;
            }
            await Task.Delay(1000);
            return await FindCbhAsync(mallID, tradeID);
        }

        private static ConsumeBonusCheckRecord BuildFromHistory(ConsBonusHistory cbh)
        {
            var record = new ConsumeBonusCheckRecord
            {
                TicketPhotoList = new List<string>(),
                Creator = "MQ",
            };
            CopyFromHistory(record, cbh);
            return record;
        }

        private static void CopyFromHistory(ConsumeBonusCheckRecord record, ConsBonusHistory cbh)
        {
            record.MallID = cbh.MallID;
            record.ConsBonusHistoryID = cbh.ID;
            record.TradeID = cbh.TradeID;
            record.TradeNo = cbh.TradeNo;
            record.TradeSerialNo = cbh.TradeSerialNo;
            record.UserID = cbh.UserID;
            record.CardNo = cbh.CardNo;
            record.Mobile = cbh.Mobile;
            record.ShopID = cbh.ShopID;
            record.ShopName = cbh.ShopName;
            record.ShopCode = cbh.ShopCode;
            record.Amount = cbh.Amount;
            record.Bonus = cbh.Bonus;
            record.ConsBonusOrigin = cbh.ConsBonusOrigin;
            record.TradeTime = cbh.TradeTime;
            record.RecordCreateTime = cbh.CreateTime;
            record.RecordUser = cbh.Creator;
        }

        /// <summary>
        /// 补全或直写时按流水终态落点：已作废/已退货 → 无需核查，否则待核查。
        /// </summary>
        private static void ApplyTerminal(ConsumeBonusCheckRecord record, ConsBonusHistory cbh)
        {
            var now = DateTime.Now;
            if (cbh.DataStatus == DataStatus.Invalid)
            {
                record.CheckStatus = ConsumeBonusCheckStatus.NoNeed;
                record.HandleType = CheckHandleType.Discard;
                record.HandleTime = now;
                return;
            }
            if (cbh.ReturnAmount > 0 || cbh.ReturnBonus > 0)
            {
                record.CheckStatus = ConsumeBonusCheckStatus.NoNeed;
                record.HandleType = CheckHandleType.Return;
                record.HandleTime = now;
                return;
            }
            record.CheckStatus = ConsumeBonusCheckStatus.WaitCheck;
            record.HandleType = CheckHandleType.None;
            record.HandleTime = null;
        }

        /// <summary>
        /// TradeID→Consume.RefID→Cs(IncNo)/Pos(ID)；照片取 Consume；模板按 ShopID 快照；补录时间取业务表
        /// </summary>
        private static async Task EnrichFromSourceAsync(ConsumeBonusCheckRecord record, ConsBonusHistory cbh)
        {
            Mc.ClientUser.Entity.Consumes.Consume consume = null;
            if (!string.IsNullOrEmpty(cbh.TradeID))
            {
                consume = await consumeRepo.GetAsync(
                    t => t.MallID == cbh.MallID && t.TradeID == cbh.TradeID,
                    readPreference: ReadPreference.PrimaryPreferred);
            }
            if (consume != null)
            {
                if (consume.ConsumePhotoList != null && consume.ConsumePhotoList.Count > 0)
                {
                    record.TicketPhotoList = consume.ConsumePhotoList;
                }
                record.SourceRefID = consume.RefID;
            }

            if (cbh.ConsBonusOrigin == ConsBonusOrigin.CRMRecord
                && consume != null
                && long.TryParse(consume.RefID, out long csIncNo)
                && csIncNo > 0)
            {
                var cs = await csTicketBonusRepo.GetAsync(
                    t => t.MallID == cbh.MallID && t.CsTicketBonusIncNo == csIncNo,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (cs != null)
                {
                    record.SourceTicketID = cs.ID;
                    record.RecordCreateTime = cs.CreateTime;
                    record.RecordUser = string.IsNullOrWhiteSpace(cs.Approver) ? cbh.Creator : cs.Approver;
                    record.IsMallReceiptSnapshot = cs.IsMallReceiptSnapshot;
                }
            }
            else if (cbh.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus
                && consume != null
                && long.TryParse(consume.RefID, out long posId)
                && posId > 0)
            {
                var pos = await posTicketBonusRepo.GetAsync(
                    t => t.ID == posId,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (pos != null)
                {
                    record.SourceTicketID = pos.ID;
                    record.RecordCreateTime = pos.CreateTime;
                    record.RecordUser = string.IsNullOrWhiteSpace(pos.Approver) ? cbh.Creator : pos.Approver;
                    record.IsMallReceiptSnapshot = pos.IsMallReceiptSnapshot;
                }
            }

            long? shopId = cbh.ShopID;
            if (shopId.HasValue && shopId.Value > 0)
            {
                var tpl = await shopReceiptTemplateRepo.GetAsync(
                    t => t.MallID == cbh.MallID && t.ShopID == shopId.Value && t.Status == Status.Normal,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (tpl != null)
                {
                    record.InnerTemplatePhoto = tpl.InnerTemplatePhoto;
                    record.InnerRemark = tpl.InnerRemark;
                }
            }
        }

        private static bool OnReturnBonusHistory(string message)
        {
            try
            {
                var mq = JsonConvert.DeserializeObject<MQReturnBonusHistory>(message);
                if (mq == null || mq.MallID == 0 || mq.ConsBonusHistoryID <= 0)
                {
                    return true;
                }
                if (!CheckEnabled(mq.MallID).Result)
                {
                    return true;
                }
                return HandleReturnBonusHistory(mq).Result;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, message);
                return true;
            }
        }

        /// <summary>
        /// UC 退货成功且 RBH 已入库后发布；用 ConsBonusHistoryID 直接回写，不反查
        /// </summary>
        private static async Task<bool> HandleReturnBonusHistory(MQReturnBonusHistory mq)
        {
            var now = DateTime.Now;
            // 原子回写：仅 WaitCheck 态；预标记态 → 核查不通过(退货)，非预标记 → 无需核查(已执行退货)。终态须清预标记。
            var updated = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.MallID == mq.MallID && t.ConsBonusHistoryID == mq.ConsBonusHistoryID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck && t.ReturnProcessing,
                ConsumeBonusCheckRecordRepo.Update.Set(t => t.CheckStatus, ConsumeBonusCheckStatus.UnPassed)
                    .Set(t => t.HandleType, CheckHandleType.Return)
                    .Set(t => t.ReturnProcessing, false)
                    .Set(t => t.HandleTime, now)
                    .Set(t => t.UpdateTime, now));
            if (updated == null)
            {
                await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                    t => t.MallID == mq.MallID && t.ConsBonusHistoryID == mq.ConsBonusHistoryID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck,
                    ConsumeBonusCheckRecordRepo.Update.Set(t => t.CheckStatus, ConsumeBonusCheckStatus.NoNeed)
                        .Set(t => t.HandleType, CheckHandleType.Return)
                        .Set(t => t.ReturnProcessing, false)
                        .Set(t => t.HandleTime, now)
                        .Set(t => t.UpdateTime, now));
            }
            return true;
        }

        private static bool OnBonusInvalid(string message)
        {
            try
            {
                var mq = JsonConvert.DeserializeObject<MQBonusInvalid>(message);
                if (mq == null || mq.MallID == 0 || string.IsNullOrEmpty(mq.TradeID))
                {
                    return true;
                }
                if (!CheckEnabled(mq.MallID).Result)
                {
                    return true;
                }
                return HandleBonusInvalid(mq).Result;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, message);
                return true;
            }
        }

        private static async Task<bool> HandleBonusInvalid(MQBonusInvalid mq)
        {
            var now = DateTime.Now;
            // 两态回写：核查页发起(预标记 DiscardProcessing)→核查不通过(作废)；其它途径→无需核查(已执行作废)。终态须清预标记。
            var updated = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.MallID == mq.MallID && t.TradeID == mq.TradeID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck && t.DiscardProcessing,
                ConsumeBonusCheckRecordRepo.Update.Set(t => t.CheckStatus, ConsumeBonusCheckStatus.UnPassed)
                    .Set(t => t.HandleType, CheckHandleType.Discard)
                    .Set(t => t.DiscardProcessing, false)
                    .Set(t => t.HandleTime, now)
                    .Set(t => t.UpdateTime, now));
            if (updated == null)
            {
                await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                    t => t.MallID == mq.MallID && t.TradeID == mq.TradeID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck,
                    ConsumeBonusCheckRecordRepo.Update.Set(t => t.CheckStatus, ConsumeBonusCheckStatus.NoNeed)
                        .Set(t => t.HandleType, CheckHandleType.Discard)
                        .Set(t => t.DiscardProcessing, false)
                        .Set(t => t.HandleTime, now)
                        .Set(t => t.UpdateTime, now));
            }
            return true;
        }
    }
}
