using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Config
{
    /// <summary>
    /// 保存商户券基础配置
    /// </summary>
    public class SaveShopConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否开启商户券审核
        /// </summary>
        public bool IsAuditShopRule { get; set; }
    }
}
