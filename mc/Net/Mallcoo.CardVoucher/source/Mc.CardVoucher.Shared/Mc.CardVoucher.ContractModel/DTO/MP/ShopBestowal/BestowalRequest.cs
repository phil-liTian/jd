using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal
{
    /// <summary>
    /// 确认赠与（支持批量赠与） 接口入参
    /// </summary>
    public class BestowalRequest : RequestModel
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
        /// 赠与明细【必填】
        /// </summary>
        public List<BestowalDetailModel> Details { get; set; }
    }

    /// <summary>
    /// 赠与明细
    /// </summary>
    public class BestowalDetailModel
    {
        /// <summary>
        /// 要赠与的券模板ID【必填】
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 赠与数量【必填】
        /// </summary>
        public int Count { get; set; }
    }
}
