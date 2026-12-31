using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 身份证认证 响应DTO
    /// </summary>
    public class CheckIdCardAuthenticationModel
    {
        /// <summary>
        /// 是否认证通过：true|认证通过，false|认证不通过
        /// </summary>
        public bool PassAuthentication { get; set; }
        /// <summary>
        /// 认证记录是否来自缓存
        /// </summary>
        public bool IsFromCache { get; set; }
        /// <summary>
        /// 身份认证信息详情
        /// </summary>
        public IdCardDetails IdCardDetails { get; set; }
    }


    /// <summary>
    /// 身份认证信息详情
    /// </summary>
    public class IdCardDetails
    {
        /// <summary>
        /// 地址
        /// </summary>
        public string addr { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string addrCode { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string area { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public string birth { get; set; }
        //
        public string checkBit { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }
        //
        public string length { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string sex { get; set; }
    }
}
