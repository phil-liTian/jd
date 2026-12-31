using Mc.Settlement.Entity;
using Mc.Settlement.MQ;
using Mc.Settlement.MQ.Model;
using Mc.Settlement.Repository.Implements;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Service.MQSubscribe
{
    /// <summary>
    /// 资金使用
    /// </summary>
    public class BusinessUseSub
    {
        private MQClient _client;
        private readonly BusinessUseDetailRepository _businessUseDetailRepository;
        private readonly AutoIncrementedRepository _autoIncrementedRepository;
        private readonly CashPoolingRepository _cashPoolingRepository;
        public BusinessUseSub(MQClient client, BusinessUseDetailRepository businessUseDetailRepository, AutoIncrementedRepository autoIncrementedRepository, CashPoolingRepository cashPoolingRepository)
        {
            _client = client;
            _businessUseDetailRepository = businessUseDetailRepository;
            _autoIncrementedRepository = autoIncrementedRepository;
            _cashPoolingRepository = cashPoolingRepository;
        }
        public void Sub()
        {
            _client.mqclient.Recived<MQ_Sub_BusinessUseDetail>("Settlement.BusinessUse", BusinessUse);
            // return Task.CompletedTask;
        }
        private bool BusinessUse(MQ_Sub_BusinessUseDetail detail)
        {
            var hasbud = _businessUseDetailRepository.Exists(t => t.RefID == detail.RefID && t.CashBusinessID == detail.CashBusinessID, readPreference: ReadPreference.PrimaryPreferred);
            if (hasbud == false)
            {
                //var cashpooling = _cashPoolingRepository.Get(t => t.MallID == detail.MallID && t.CashPlatformID == detail.CashPlatformID && t.ISPNO == detail.ISPNO && t.Status == Enum.Status.Normal);
                //if (cashpooling != null)
                //{

                //    _cashPoolingRepository.FindOneAndUpdate(t => t.ID == cp.ID && t.Status == Enum.Status.Normal && t.AvailableMoney >= request.Amount, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), -request.Amount));
                //}
                double amount = 0;
                if (detail.UseType == Enum.UseType.Use)
                {
                    amount = detail.Amount;
                }
                else if (detail.UseType == Enum.UseType.Cancle)
                {
                    amount = -detail.Amount;
                }

                var cashpooling = _cashPoolingRepository.FindOneAndUpdate(t => t.MallID == detail.MallID && t.CashPlatformID == detail.CashPlatformID && t.MchNo == detail.ISPNO && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.UseMoney), amount));

                var bud = new BusinessUseDetail()
                {
                    MallID = detail.MallID,
                    UseType = detail.UseType,
                    Amount = detail.Amount,
                    No = (_autoIncrementedRepository.GetIncValue(detail.MallID, "BusinessUseDetail", "NO", 10000, 1)).ToString(),
                    CashPlatformID = detail.CashPlatformID,
                    CashPoolingID = cashpooling != null ? cashpooling.ID : 0,
                    CashBusinessID = detail.CashBusinessID,
                    //BusinessCashDetailID=detail.bus
                    RefID = detail.RefID,
                    OneBusRefID = detail.OneBusRefID,
                    TwoBusRefID = detail.TwoBusRefID,
                    //Creator = detail.Creator,
                    //CreatorID = detail.CreatorID,
                    MallCashNo = detail.MallCashNo,
                    OneBusRefNO = detail.OneBusRefNO,
                    TwoBusRefNO = detail.TwoBusRefNO,
                    OptionTime = detail.OptionTime,
                };
                _businessUseDetailRepository.Insert(bud, writeConcern: WriteConcern.Acknowledged);
            }
            return true;
        }
    }
}
