using Mc.ClientUser.App.Business.ThirdPartyCenter.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.App.Business.ThirdPartyCenter.Interface
{
    /// <summary>
    /// 积分
    /// </summary>
    public interface IBonus
    {
        /// <summary>
        /// 查询积分
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        BonusBModel GetBonus(long mallid,string userid,string mobile, string password);

        /// <summary>
        /// 更新积分
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="bonus"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        bool UpdateBonus(long mallid, string userid,string mobile, double bonus, string password);

    }
}
