using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Deposit
{
    /// <summary>
    /// 
    /// </summary>
    public class DepositRechargeResponse : ResponseModel<List<DepositRechargeModel>>
    {
    }
  

    public class DepositGlobalConfigModel
    {
        public DepositGlobalModel DepositConfig { get; set; }
    }

    public class DepositGlobalModel
    {
        public List<DepositRechargeModel> Recharge { get; set; }
    }
    public class DepositRechargeModel
    {
        public string RKEY { get; set; }
        public string RVALUE { get; set; }
        public string RDES { get; set; }

    }

}
