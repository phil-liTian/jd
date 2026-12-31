using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class MemberProCheckResult
    {
        /// <summary>
        /// 商场是否开通付费会员
        /// </summary>
        public bool IsGranted { get; set; }

        /// <summary>
        /// 商场配置的付费会员名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 展示协议（true：展示，false：不展示）
        /// </summary>
        public bool ShowAgreement { get; set; }
    }
}