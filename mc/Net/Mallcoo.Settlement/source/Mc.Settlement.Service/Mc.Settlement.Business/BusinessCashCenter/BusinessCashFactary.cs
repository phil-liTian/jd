using Mc.Settlement.Business.BusinessCashCenter.Tactics;
using Mc.Settlement.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business.BusinessCashCenter
{
    public class BusinessCashFactary
    {
        private BusinessCashDetailTac _businessCashDetailTac;
        private BusinessUseDetailTac _businessUseDetailTac;

        public BusinessCashFactary(BusinessCashDetailTac businessCashDetailTac, BusinessUseDetailTac businessUseDetailTac)
        {
            _businessCashDetailTac = businessCashDetailTac;
            _businessUseDetailTac = businessUseDetailTac;
        }
        public  BusinessCashSuper HandlerFactory(Enum.PreType pretype)
        {
            switch (pretype)
            {
                case Enum.PreType.Occupy:
                case Enum.PreType.Return:
                    return _businessCashDetailTac;
                case Enum.PreType.Use:
                case Enum.PreType.UseReturn:
                    return _businessUseDetailTac;
                default:
                    return null;
            }
        }
    }
}
