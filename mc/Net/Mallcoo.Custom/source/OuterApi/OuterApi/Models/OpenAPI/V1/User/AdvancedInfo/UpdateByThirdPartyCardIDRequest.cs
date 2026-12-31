using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.OpenAPI.V1.User.AdvancedInfo
{
    /// <summary>
    /// 会员信息变更
    /// </summary>
    public class UpdateByThirdPartyCardIDRequest
    {
        /// <summary>
        /// 第三方会员ID（crm会员ID），若需更新会员卡ID，此处输入的为更新前的会员卡ID
        /// </summary>
        public string ThirdPartyCardID { get; set; }
        /// <summary>
        /// VipGrade(当前会员等级的第三方卡代码);
        /// Bonus(当前积分，必填);
        /// ThirdPartyCardID(第三方会员ID, 非必填);
        /// ThirdPartyCardNo(第三方会员卡号，非必填，若更新会员卡ID时会员卡号发生变化，则必须传入)
        /// </summary>
        public Dictionary<string,string> UpdateDic { get; set; }
    }
}