using Mc.PayCenter.Enum;
using System.Runtime.Serialization;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 结算金额确认结果
    /// </summary>
    [DataContract(Name = "d")]
    public class SettlementCheckResponse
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
