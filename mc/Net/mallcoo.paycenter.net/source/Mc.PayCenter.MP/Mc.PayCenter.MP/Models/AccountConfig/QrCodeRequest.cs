using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class QrCodeRequest
    {

        /// <summary>
        /// 申请进件Id
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 申请状态
        /// </summary>
        public MerchantState ApplyMentState { get; set; }
    }
}