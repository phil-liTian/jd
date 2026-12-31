using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanAcitivity
{


    public class GetBuyChanceActivityResponse : ResponseModel<GetBuyChanceActivityModel>
    {

    }

    public class GetBuyChanceActivityModel
    {
        /// <summary>
        /// 购买机会数量
        /// </summary>
        public int BuyChanceTotalLimit { get; set; }

        /// <summary>
        /// 是否营销活动购买机会限购
        /// </summary>
        public bool IsBuyChanceLimit { get; set; }

        /// <summary>
        /// 可使用的购买机会
        /// </summary>
        public int CanUseBuyChance { get; set; }

    }
}
