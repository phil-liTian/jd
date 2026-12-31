using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.OpenAPI.V1.User
{
    /// <summary>
    /// 手机号直接开通会员卡
    /// </summary>
    public class OpenByMobile
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public int? DataSource { get; set; }
    }
    /// <summary>
    /// 手机号直接开通会员卡
    /// </summary>
    public class OpenUserModel
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

    }
}