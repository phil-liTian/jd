using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class RemoveUserData
    {
        /// <summary>
        /// 原UserID
        /// </summary>
        public long OldUserID { get; set; }
        /// <summary>
        /// 新UserID
        /// </summary>
        public long NewUserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}