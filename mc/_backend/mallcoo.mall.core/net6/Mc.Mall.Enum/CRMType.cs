using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 集团CRM类型
    /// </summary>
   public enum CRMType
    {
        /// <summary>
        /// 未知|0
        /// </summary>
        UnKnown = 0,
        /// <summary>
        /// 云单商场|1
        /// </summary>
        CloudSingleMall = 1,
        /// <summary>
        /// 第三方CRM|2
        /// </summary>
        ThirdCRM = 2,
        /// <summary>
        /// 云集团版CRM|3
        /// </summary>
        CloudGroupCRM = 3,
        /// <summary>
        /// 私有化集团版2.0|4
        /// </summary>
        PrivateGroupCRM2 = 4,
        /// <summary>
        /// 私有化集团版3.0|5
        /// </summary>
        PrivateGroupCRM3 = 5,
        /// <summary>
        /// 云集团版3.0|6
        /// </summary>
        CloudGroupCRM3 = 6,
    }
}
