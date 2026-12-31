using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 商户进件信息保存请求体
    /// </summary>
    public class ShopApplyMentInfoSaveRequest
    {
        /// <summary>
        /// 提交数据
        /// </summary>
        public string FormData { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
    }
}