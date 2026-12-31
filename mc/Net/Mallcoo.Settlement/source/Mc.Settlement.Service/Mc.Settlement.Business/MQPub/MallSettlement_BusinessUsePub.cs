using Mc.Settlement.Entity;
using Mc.Settlement.MQ;
using Mc.Settlement.Repository.Implements;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business.MQPub
{
    public class MallSettlement_BusinessUsePub : Base_BusinessUsePub
    {
        private MQClient _client;
        private readonly BusinessUseDetailRepository _businessUseDetailRepository;
        private readonly AutoIncrementedRepository _autoIncrementedRepository;
        private readonly CashPoolingRepository _cashPoolingRepository;
        public MallSettlement_BusinessUsePub(MQClient client, BusinessUseDetailRepository businessUseDetailRepository, AutoIncrementedRepository autoIncrementedRepository, CashPoolingRepository cashPoolingRepository)
        {
            _client = client;
            _businessUseDetailRepository = businessUseDetailRepository;
            _autoIncrementedRepository = autoIncrementedRepository;
            _cashPoolingRepository = cashPoolingRepository;
        }
        protected override void Pub(Occupy_ONS onsmodel, BusinessUseDetail businessUseDetail)
        {
            //throw new NotImplementedException();
        }

    }
}
