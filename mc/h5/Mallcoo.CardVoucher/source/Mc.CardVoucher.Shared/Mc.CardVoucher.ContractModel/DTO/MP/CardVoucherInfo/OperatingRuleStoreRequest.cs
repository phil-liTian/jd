using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 操作券模板库存 入参
    /// </summary>
    public class OperatingRuleStoreRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 增减的库存（增加是正数，减少是负数）
        /// </summary>
        public int StoreCount { get; set; }
    }
}
