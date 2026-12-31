using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Models
{
    /// <summary>
    /// 头部菜单
    /// </summary>
    public class HeadMenu
    {
        /// <summary>
        /// 平台Logo
        /// </summary>
        public A Logo { get; set; }

        /// <summary>
        /// 顶部标签集合
        /// </summary>
        public List<A> TopList { get; set; }

        /// <summary>
        /// 底部标签集合
        /// </summary>
        public List<A> BottomList { get; set; }
    }
}