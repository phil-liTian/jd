using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 结算中心资金使用确认
    /// </summary>
    public class SettlementConfirmRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Mallcoo业务资金占用关联ID【商场资金池ID+资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 资金操作类型
        /// </summary>
        public SettlementOperateType PreType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return RefID;
        }
    }
}
