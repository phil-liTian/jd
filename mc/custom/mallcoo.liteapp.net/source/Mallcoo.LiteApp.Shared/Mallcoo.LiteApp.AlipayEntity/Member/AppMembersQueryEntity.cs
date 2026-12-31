using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.Member
{
    /// <summary>
    /// 应用查询成员列表
    /// </summary>
    public class AppMembersQueryEntity : BaseAlipayMiniRequest
    {
        /// <summary>
        /// 查询的成员角色类型，枚举支持：DEVELOPER：开发者。EXPERIENCER：体验者
        /// </summary>
        public string role { get; set; }
    }
}
