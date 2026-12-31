using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.StandardClient
{
    internal class APIUrl
    {
        /// <summary>
        /// Get用户
        /// </summary>
        internal const string GetUser = "Standard/Standard/GetUser";
        /// <summary>
        /// Get会员
        /// </summary>
        internal const string GetMallCard = "Standard/Standard/GetMallCard";
        /// <summary>
        /// 修改积分
        /// </summary>
        internal const string ModifyVipBonus = "Standard/Standard/ModifyVipBonus";
        /// <summary>
        /// 积分回滚
        /// </summary>
        internal const string BonusRollback = "Standard/Standard/BonusRollback";
        /// <summary>
        /// 获取lightuid
        /// </summary>
        internal const string GetLightUID = "Standard/Standard/GetLightUID";
        #region GetConsumeBonusList
        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        internal const string GetConsumeBonusList = "Standard/Standard/GetConsumeBonusList";
        #endregion

        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        internal const string GetUserForOpen = "Standard/Standard/GetUserForOpen";

        /// <summary>
        /// 获取 SNS用户OpenID
        /// </summary>
        internal const string GetUserSNSInfo = "Standard/Standard/GetUserSNSInfo";
        /// <summary>
        /// 积分回滚
        /// </summary>
        internal const string ModifyVipBonusRevoke = "Standard/Standard/ModifyVipBonusRevoke";
    }
}
