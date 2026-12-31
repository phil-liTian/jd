using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Request
{
    public  class UpdateRedeemConfigRequest:BaseMallIDRequest
    {
        /// <summary>
        ///头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 兑换须知
        /// </summary>
        public string ExchangeNotes { get; set; }
    }
}
