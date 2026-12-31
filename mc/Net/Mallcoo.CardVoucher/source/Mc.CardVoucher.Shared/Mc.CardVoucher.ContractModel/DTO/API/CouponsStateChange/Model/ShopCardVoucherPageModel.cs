using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange
{
    /// <summary>
    /// 商户级 卡券列表的Model
    /// </summary>
    public class ShopCardVoucherPageModel : CardVoucherPageModel
    {
        /// <summary>
        /// 券模板可以修改（true：可以，false：不行）
        /// </summary>
        public bool RuleCanEdit { get; set; }
    }
}
