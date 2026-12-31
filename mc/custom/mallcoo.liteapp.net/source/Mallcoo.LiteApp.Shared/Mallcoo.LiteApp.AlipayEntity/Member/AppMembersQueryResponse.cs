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
    public class AppMembersQueryResponse : BaseAlipayMiniResponse
    {
        public List<AppMemberInfo> appMemberInfos { get; set; }
    }

    public class AppMemberInfo
    {
        public string user_id { get; set; }
        public string nick_name { get; set; }
        public string portrait { get; set; }
        /// <summary>
        /// 成员的状态，VALID-有效，UNCONFIRMED-未确认，TIMEOUT-已经失效，REFUSED-用户拒绝
        /// </summary>
        public string status { get; set; }
        public string gmt_join { get; set; }
        public string logon_id { get; set; }
        public string gmt_invite { get; set; }
        public string role { get; set; }
    }
}
