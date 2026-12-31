using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.YuYuan
{
    /// <summary>
    /// 错误信息
    /// </summary>
    public class ErrorOrgModel
    {
        /// <summary>
        /// 行号
        /// </summary>
        [SubDisplayName("行号", 1)]
        public int LineNum { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        [SubDisplayName("商户ID", 2)]
        public string  ShopID { get; set; }

        /// <summary>
        /// 设备号
        /// </summary>
        [SubDisplayName("设备号", 3)]
        public string DeviceId { get; set; }
        /// <summary>
        /// 错误
        /// </summary>
        [SubDisplayName("错误信息", 4)]
        public string ErrMsg { get; set; }
    }
}