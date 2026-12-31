using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 团购限购Dto
    /// </summary>
    public class TuanBuyLimitDto
    {
        /// <summary>
        /// 是否开启限购
        /// </summary>
        public bool IsOpenLimit { get; set; }
        /// <summary>
        /// 限购数量
        /// </summary>
        public int BuyLimitQuantity { get; set; }
        /// <summary>
        /// 适用限购类型
        /// </summary>
        public BuyLimitType buyLimitType { get; set; }

        /// <summary>
        /// 可购买数量
        /// </summary>
        public int BuyableQuantity { get; set; }
    }
}
