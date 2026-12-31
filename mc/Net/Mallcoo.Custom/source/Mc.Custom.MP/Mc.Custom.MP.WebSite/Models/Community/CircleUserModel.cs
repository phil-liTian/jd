using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Community
{
    public class CircleUserModel
    {
        /// <summary>
        /// 圈子Id
        /// </summary>
        [SubDisplayName("圈子Id", 1)]
        public long CircleID { get; set; }
        /// <summary>
        /// 圈子名称
        /// </summary>
        [SubDisplayName("圈子名称",2)]
        public string CircleName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        [SubDisplayName("圈内用户昵称", 3)]
        public string NickName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("圈内用户手机号", 4)]
        public string Mobile { get; set; }
        /// <summary>
        /// 圈内用户会员卡号
        /// </summary>
        [SubDisplayName("圈内用户会员卡号", 5)]
        public string CardNo { get; set; }
    }
}