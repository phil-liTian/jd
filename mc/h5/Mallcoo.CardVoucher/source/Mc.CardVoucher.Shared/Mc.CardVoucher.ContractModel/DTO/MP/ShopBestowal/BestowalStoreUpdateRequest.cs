using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal
{
    public class BestowalStoreUpdateRequest : RequestModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【必填】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 要修改的券模板ID【必填】
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 修改的库存数量（正数是增加，负数是减少）【必填】
        /// </summary>
        public int Count { get; set; }
    }
}
