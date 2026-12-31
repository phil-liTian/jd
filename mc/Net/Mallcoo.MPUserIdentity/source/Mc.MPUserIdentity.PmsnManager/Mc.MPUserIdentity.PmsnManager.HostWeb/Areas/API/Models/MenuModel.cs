using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Models
{
    /// <summary>
    /// 菜单实体
    /// </summary>
    public class MenuModel
    {
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 左侧菜单
        /// </summary>
        public List<Menu> LeftMenu { get; set; }

        /// <summary>
        /// 模板地址
        /// </summary>
        public string PageTempUrl { get; set; }
        /// <summary>
        /// 按权限判断的第一个可访问地址
        /// </summary>
        public string FirstUrl { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MenuModel()
        {
            LeftMenu = new List<Menu>();
        }
    }
}