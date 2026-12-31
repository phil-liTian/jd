using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    public class DiscardConsBonusMQRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary> 
        /// CRM用户ID 
        /// </summary> 
        public string CardRefID { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 备注(作废原因)
        /// </summary>
        public string Desc { get; set; }
    }
}
