using Mc.ClientUser.App.Business.ThirdPartyCenter.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.App.Business.ThirdPartyCenter.Interface
{
    /// <summary>
    /// 会员卡
    /// </summary>
    public interface IMemberCard
    {
        /// <summary>
        /// 查询积分
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        MemberCardBModel GetMember(long mallid, string userid, string mobile, string password);
    }
}
