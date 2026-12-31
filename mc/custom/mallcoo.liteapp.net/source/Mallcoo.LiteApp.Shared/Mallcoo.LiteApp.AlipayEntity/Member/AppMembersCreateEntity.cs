using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.Member
{
    /// <summary>
    /// 应用添加成员
    /// </summary>
    public class AppMembersCreateEntity : BaseAlipayMiniRequest
    {
        public string logon_id { get; set; }
        public string role { get; set; }
    }
}
