using Mc.PayCenter.Entity.PayAccountConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class PayDepositAddModel
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 保证金
        /// </summary>
        public decimal DepositAmount { get; set; }


        public PayDepositConfig ToConfig()
        {
            var config = new PayDepositConfig
            {
                ID = MallId,
                DepositAmount = DepositAmount,
            };

            return config;
        }
    }
}