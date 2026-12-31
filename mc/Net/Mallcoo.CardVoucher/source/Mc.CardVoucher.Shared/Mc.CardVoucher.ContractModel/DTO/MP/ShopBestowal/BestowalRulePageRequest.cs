using Mc.CardVoucher.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal
{
    /// <summary>
    /// 商家券模板赠与商场列表 接口入参
    /// </summary>
    public class BestowalRulePageRequest : RequestModel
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
        /// 券名称搜索【选填】
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券类型【选填】
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 当前页码，从 1 开始【必填】
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数【必填】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 有剩余库存（true：有剩余库存，false：全部）【选填】
        /// </summary>
        public bool IsStock { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BestowalRulePageRequest()
        {
            PageIndex = 1;
            PageSize = 20;
            IsStock = false;
        }
    }
}
