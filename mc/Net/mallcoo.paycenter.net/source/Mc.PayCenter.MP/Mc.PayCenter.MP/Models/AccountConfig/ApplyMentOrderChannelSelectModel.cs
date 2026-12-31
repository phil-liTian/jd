using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class ApplyMentOrderChannelSelectModel
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long ShopAccountId { get; set; }
    }
}