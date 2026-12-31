using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.MPUserIdentity.ContractModel.AppAuth.Response
{
    public class OpenLoginResponse
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 密码（密文）
        /// </summary>
        public string PassWord { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户所属商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// Ticket（跨域专用）
        /// </summary>
        public string Ticket { get; set; }
    }
}