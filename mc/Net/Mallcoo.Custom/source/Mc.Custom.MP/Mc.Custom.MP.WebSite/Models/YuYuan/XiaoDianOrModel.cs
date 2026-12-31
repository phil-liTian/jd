using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.YuYuan
{
    public class XiaoDianOrModel
    {
        /// <summary>
        /// 门店ID
        /// </summary>
        [SubDisplayName("门店ID", 1)]
        public long  ShopID { get; set; }
        /// <summary>
        /// 门店名称
        /// </summary>
        [SubDisplayName("门店名称", 2)]
        public string ShopName { get; set; }
        /// <summary>
        /// 设备id
        /// </summary>
        [SubDisplayName("设备ID", 3)]
        public string DeviceId { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        [SubDisplayName("链接", 4)]
        public string OrCodeUrl { get; set; }
    }
}