using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Config
{
    /// <summary>
    /// 商场配置
    /// </summary>
    public class MallConfigModel
    {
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
