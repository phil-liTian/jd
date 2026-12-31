using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 站点ID 1：项目版CMS 2：标准版CMS 3：抽奖后台(v3) 4: POS盒子后台 5: CRM后台 6：卡券系统
    /// </summary>
    public enum MenuSiteID
    {
       
        S1Project_CMS = 1,       
        S2Basic_CMS = 2,
        S3Lottery_Backend = 3,
        S4POS_Backend = 4,
        S5CRM_Backend = 5,
        S6Coupon = 6,
    }
}
