using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MallcooOpenPlatform.User
{
    public class OpenUserModel
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 授权获取用户信息的Ticket
        /// </summary>
        public string Ticket { get; set; }
    }
}
