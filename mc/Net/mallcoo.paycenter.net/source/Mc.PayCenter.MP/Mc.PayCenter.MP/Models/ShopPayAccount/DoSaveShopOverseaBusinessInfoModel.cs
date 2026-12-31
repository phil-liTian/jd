using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    public class DoSaveShopOverseaBusinessInfoModel
    {
        /// <summary>
        /// 境外卖家经营主体名称
        /// </summary>
        public string OverseaBusinessName { get; set; }

        /// <summary>
        /// 境外卖家店铺名称
        /// </summary>
        public string OverseaShopName { get; set; }

        /// <summary>
        /// 收款人识别号，1-128长度
        /// </summary>
        public string PayeeId { get; set; }

        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 币种
        /// </summary>
        public CurrencyType Currency { get; set; }
    }
}