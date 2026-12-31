using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract.Response
{
    public class MarketingCheckChanceResponse
    {
        public bool? IsActivityGoods { get; set; }
        public bool? HasChance { get; set; }
        public string NoChanceMsg { get; set; }
        /// <summary>
        /// 额外说明信息
        /// </summary>
        public MarketingExtDescInfo extDesc { get; set; }
    }


    public class MarketingExtDescInfo
    {
        /// <summary>
        /// 当前购买机会
        /// </summary>
        public int currBuyChance { get; set; }
        /// <summary>
        /// 总购买机会
        /// </summary>
        public int totalBuyChance { get; set; }
    }
}
