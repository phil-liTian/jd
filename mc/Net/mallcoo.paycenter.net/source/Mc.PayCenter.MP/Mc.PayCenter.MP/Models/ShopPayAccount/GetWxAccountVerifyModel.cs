using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 获取微信账号验证参数
    /// </summary>
    public class GetWxAccountVerifyModel
    {
        /// <summary>
        /// 申请进件Id
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        ///进件类别
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
    }
}