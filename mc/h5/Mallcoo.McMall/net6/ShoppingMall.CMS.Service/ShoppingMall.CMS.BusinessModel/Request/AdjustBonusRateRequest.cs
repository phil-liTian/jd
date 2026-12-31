using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class AdjustBonusRateRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品积分金额换算比率（金额）
        /// </summary>
        public decimal ProductMoney { get; set; }

        /// <summary>
        /// 商品积分金额换算比率（积分）
        /// </summary>
        public decimal ProductBonus { get; set; }
    }
}
