using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 结算金额确认结果
    /// </summary>
    [DataContract(Name = "d")]
    public class SettlementConfirmResult
    {
        /// <summary>
        /// 结算中心结果处理
        /// </summary>
        public SettlementTransaction SettlementTransaction { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return SettlementTransaction.ToString();
        }

    }
}
