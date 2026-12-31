using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ITC
{
    /// <summary>
    /// 新鸿基会员卡商户礼遇
    /// </summary>
    public class XHJMemberCardShop : LBaseMPEntity
    {


        public string CategoryTitle { get; set; }
        public int CategoryID { get; set; }
        //public string CategoryIcon { get; set; }

        public string ShopID { get; set; }
        public string ShopName { get; set; }
        public string ShopIcon { get; set; }
        public string AddressExt { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; } = 0;
        public List<CardLevelDiscount> CardLevelDiscounts { get; set; }
    }

    public class CardLevelDiscount
    {
        public string CardTitle { get; set; }
        public int CardLevel { get; set; }
        public string CardID { get; set; }
        public string DiscountDescribe { get; set; }

    }


}
