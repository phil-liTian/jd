using Mc.Settlement.MQ;
using Mc.Settlement.MQ.Model;
using Mc.Settlement.Repository.Implements;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business.MQPub
{

    public class BusinessUsePub
    {
        private MallSettlement_BusinessUsePub _mallSettlement_BusinessUsePub;
        private SaleManage_BusinessUsePub _saleManage_BusinessUsePub;
        public BusinessUsePub(MallSettlement_BusinessUsePub mallSettlement_BusinessUsePub, SaleManage_BusinessUsePub saleManage_BusinessUsePub)
        {
            _mallSettlement_BusinessUsePub = mallSettlement_BusinessUsePub;
            _saleManage_BusinessUsePub = saleManage_BusinessUsePub;
        }
        public Base_BusinessUsePub GetChainOfPub()
        {
            _mallSettlement_BusinessUsePub.SetNextPub(_saleManage_BusinessUsePub);
            return _mallSettlement_BusinessUsePub;
        }
    }
}
