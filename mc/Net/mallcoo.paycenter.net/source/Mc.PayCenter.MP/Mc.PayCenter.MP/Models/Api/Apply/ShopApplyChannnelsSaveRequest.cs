using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 商户进件渠道保存请求体
    /// </summary>
    public class ShopApplyChannnelsSaveRequest
    {
        /// <summary>
        /// 增开渠道列表
        /// </summary>
        public List<ApplyChannelType> ApplyChannelList { get; set; }
        /// <summary>
        /// 进件类别1.微信收付通  2.聚合支付
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
    }
}