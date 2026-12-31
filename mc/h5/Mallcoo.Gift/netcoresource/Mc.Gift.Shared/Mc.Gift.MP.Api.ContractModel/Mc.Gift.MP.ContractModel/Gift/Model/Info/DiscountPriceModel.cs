using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class DiscountPriceModel: MallCardTypeModel
    {
        /// <summary>
        /// 等级优惠ID
        /// </summary>
        public string DiscountID { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Price { get; set; }
    }
}
