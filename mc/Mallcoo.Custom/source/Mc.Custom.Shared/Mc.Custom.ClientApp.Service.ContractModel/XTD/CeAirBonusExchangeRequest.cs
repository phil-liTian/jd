using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 兑换东航积分
    /// </summary>
    public class CeAirBonusExchangeRequest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 积分数量
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 万里行卡号
        /// </summary>
        public string CeCardNo { get; set; }
    }
}
