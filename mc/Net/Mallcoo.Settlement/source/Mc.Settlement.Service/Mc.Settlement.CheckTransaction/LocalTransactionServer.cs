using Mallcoo.Aliyun.OnsMq.Core.SDK;
using Mallcoo.Aliyun.OnsMq.Core.Server;
using Mc.Settlement.Entity;
using Mc.Settlement.ONS.Model;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Service.ContractModel;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.CheckTransaction
{
    public class LocalTransactionServer : ILocalTransactionServer
    {
        public Dictionary<string, TransactionStatus> DicStatus { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        private readonly CashBusinessRepository _cashBusinessRepository;
        private readonly BusinessCashDetailRepository _businessCashDetailRepository;
        /// <summary>
        /// 日志
        /// </summary>
        private readonly ILogger _logger;
        public LocalTransactionServer(CashBusinessRepository cashBusinessRepository, BusinessCashDetailRepository businessCashDetailRepository, ILogger<LocalTransactionServer> logger)
        {
            _cashBusinessRepository = cashBusinessRepository;
            _businessCashDetailRepository = businessCashDetailRepository;
            _logger = logger;
        }

        public bool ChangeTransactionStatus(string messageId, TransactionStatus status)
        {
            throw new NotImplementedException();
        }

        public TransactionStatus CheckTransactionStatus(Message value)
        {
            var objstr = value.getBody();
            _logger.LogInformation("半消息回查,msgid:" + value.getMsgID() + "msg:" + objstr);

            var onsmodel = Newtonsoft.Json.JsonConvert.DeserializeObject<Occupy_ONSModel>(objstr);
            var cb = _cashBusinessRepository.GetAsync(t => t.ID == onsmodel.CashBusinessID).Result;
            if (cb == null)
            {
                return TransactionStatus.Unknow;
            }
            var bcd = _businessCashDetailRepository.GetAsync(t => t.MallID == onsmodel.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == onsmodel.RefID, readPreference: ReadPreference.PrimaryPreferred).Result;
            if (bcd != null && bcd.TransactionStatus != Enum.TransactionStatus.Unkonw)
            {
                return TransactionStatus.CommitTransaction;
            }
            try
            {
                string baseurl = cb.Domain;
                Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(baseurl, timeout: 3000);

                CheckTransactionStatusRequest request = new CheckTransactionStatusRequest()
                {
                    MallID = onsmodel.MallID,
                    RefID = onsmodel.RefID
                };

                var res = client.PostAsync<CheckTransactionStatusRequest, CheckTransactionStatusResponse>("Settlement/Check", request).Result;
                if (res != null && res.Code == 1)
                {
                    if (res.Data == Enum.TransactionStatus.Commit)
                    {
                        _businessCashDetailRepository.FindOneAndUpdate(t => t.MallID == request.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == request.RefID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.Commit));
                    }
                    else if (res.Data == Enum.TransactionStatus.RollBack)
                    {
                        _businessCashDetailRepository.FindOneAndUpdate(t => t.MallID == request.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == request.RefID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.RollBack));
                    }
                    return TransactionStatus.CommitTransaction;
                }
                else
                {
                    _logger.LogError("业务接口返回状态错误,code:" + res.Code + "msg:" + res.Message);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return TransactionStatus.Unknow;
        }

        public TransactionStatus DoTransaction(Message value)
        {
            return TransactionStatus.Unknow;
            //throw new NotImplementedException();
        }
    }
}
