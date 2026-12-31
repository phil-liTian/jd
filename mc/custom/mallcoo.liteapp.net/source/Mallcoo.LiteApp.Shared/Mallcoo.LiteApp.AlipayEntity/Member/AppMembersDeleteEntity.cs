using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.Member
{
    /// <summary>
    /// 应用删除成员
    /// </summary>
    public class AppMembersDeleteEntity : BaseAlipayMiniRequest
    {
        /// <summary>
        /// 被删除成员的支付宝账户唯一标识，以2088开头
        /// </summary>
        public string user_id { get; set; }
        /// <summary>
        /// 被删除成员的角色类型，枚举支持 DEVELOPER:开发者 EXPERIENCER:体验者。
        /// </summary>
        public string role { get; set; }
    }
}
