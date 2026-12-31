using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 修改用户信息参数
    /// </summary>
    public class UserParam
    {
        /// <summary>
        /// 参数类型 1：修改用户图像，2：用户真是姓名修改，3：用户手机号修改
        /// </summary>
        public int ParaType { get; set; }

        /// <summary>
        /// 参数值
        /// </summary>
        public string ParaValue { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
             
    }

    /// <summary>
    /// 修改用户信息参数
    /// </summary>
    public class UserInfoParam
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 真是姓名
        /// </summary>
        public string RealName { get; set; }

    }

    /// <summary>
    /// 发送手机号
    /// </summary>
    public class SendMobile
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VeriCode { get; set; }

    }

    /// <summary>
    /// 通过手机号找回密码
    /// </summary>
    public class RetrievePassportRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VeriCode { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string UserPassport { get; set; }

        /// <summary>
        /// 第二次用户密码
        /// </summary>
        public string UserPassportTwo { get; set; }

    }

}
