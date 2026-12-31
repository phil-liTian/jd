using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 商圈收付通进件信息
    /// </summary>
    public class ApplyMentInfoWxbCircleModel
    {
        /// <summary>
        /// 进件大类
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        /// 申请状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enable { get; set; }
        
        /// <summary>
        /// 收款账号类型
        /// </summary>
        public ReceiversType PaymentAccountType { get; set; }
        /// <summary>
        /// 微信收款商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 收款账号主体公司名称 
        /// </summary>
        public string MchName { get; set; }
    }
}