using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 结算中心校验请求参数
    /// </summary>
    public class SettlementCheckRequest : RequestModel,IRequestValidate, ISearchKey
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Mallcoo业务资金占用关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 资金操作类型
        /// </summary>
        public SettlementOperateType PreType { get; set; }

        public string GetSearchKey()
        {
            return RefID;
        }

        public bool Validate()
        {
            if (MallID <= 0) { return false; }
            if (string.IsNullOrEmpty(RefID)) { return false; }
            return true;
        }
    }
}
