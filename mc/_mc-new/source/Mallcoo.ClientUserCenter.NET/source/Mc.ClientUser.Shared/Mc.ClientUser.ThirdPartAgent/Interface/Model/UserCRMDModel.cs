using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Interface.Model
{
    public class UserCRMDModel
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 名单类型 0：未设置，1：黑名单，2：白名单
        /// </summary>
        public int BlackWhite { get; set; }
    }
}
