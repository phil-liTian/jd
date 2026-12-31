using Mallcoo.Aliyun.OnsMq.Core.SDK;
using Mc.Settlement.Business.Interface;
using Mc.Settlement.Entity;
using Mc.Settlement.ONS.Model;
using Mc.Settlement.Repository.Implements;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service.ONSConsume
{
    public class SettlementEnsure : ISettlementEnsure
    {
        private static BusinessCashPoolingRepository _businessCashPoolingRepository;
        private static BusinessCashDetailRepository _businessCashDetailRepository;
        private static CashPoolingRepository _cashPoolingRepository;
        /// <summary>
        /// 日志
        /// </summary>
        private readonly ILogger _logger;
        public SettlementEnsure(BusinessCashPoolingRepository businessCashPoolingRepository, BusinessCashDetailRepository businessCashDetailRepository, CashPoolingRepository cashPoolingRepository, ILogger<SettlementEnsure> logger)
        {
            _businessCashPoolingRepository = businessCashPoolingRepository;
            _businessCashDetailRepository = businessCashDetailRepository;
            _cashPoolingRepository = cashPoolingRepository;
            _logger = logger;
        }
        /// <summary>
        /// 资金操作确认
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public Mallcoo.Aliyun.OnsMq.Core.SDK.ConsumerAction MallSettlementEnsure(Message msg)
        {
            var objstr = msg.getBody();
            _logger.LogDebug("消息消费,msgid:" + msg.getMsgID() + "msg:" + objstr);
            var onsmodel = Newtonsoft.Json.JsonConvert.DeserializeObject<Occupy_ONSModel>(objstr);
            CashPooling checkcp = null;
            var bcd = _businessCashDetailRepository.GetAsync(t => t.MallID == onsmodel.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == onsmodel.RefID, readPreference: ReadPreference.PrimaryPreferred).Result;
            if (bcd != null && string.IsNullOrEmpty(bcd.ConsumeRefID))
            {
                if (bcd.TransactionStatus == Enum.TransactionStatus.Commit)
                {
                    if (bcd.OprationType == Enum.OprationType.Occupy)
                    {
                        checkcp = _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.LockMoney), -bcd.Amount).Inc(nameof(CashPooling.OccupyMoney), bcd.Amount)).Result;
                    }
                    else if (bcd.OprationType == Enum.OprationType.Return)
                    {
                        checkcp = _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), bcd.Amount)).Result;
                    }
                }
                else if (bcd.TransactionStatus == Enum.TransactionStatus.RollBack)
                {
                    if (bcd.OprationType == Enum.OprationType.Occupy)
                    {
                        checkcp = _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), bcd.Amount).Inc(nameof(CashPooling.LockMoney), -bcd.Amount)).Result;
                    }
                    else if (bcd.OprationType == Enum.OprationType.Return)
                    {
                        checkcp = _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.OccupyMoney), bcd.Amount)).Result;
                    }
                }
                if (checkcp != null)
                {
                    bcd.ConsumeRefID = bcd.CashPoolingID + bcd.CashBusinessID + bcd.RefID;
                    _businessCashDetailRepository.UpdateOne(t => t.ID == bcd.ID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.ConsumeRefID), bcd.ConsumeRefID).Set(nameof(BusinessCashDetail.CurrentPoolingAvailableMoney), checkcp.AvailableMoney).Set(nameof(BusinessCashDetail.CurrentPoolingOccupyMoney),checkcp.OccupyMoney));
                }

            }
            return Mallcoo.Aliyun.OnsMq.Core.SDK.ConsumerAction.CommitMessage;
        }
    }
}
