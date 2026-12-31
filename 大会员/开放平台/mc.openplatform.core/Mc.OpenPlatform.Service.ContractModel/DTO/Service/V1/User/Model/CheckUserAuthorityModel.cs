using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model
{
    /// <summary>
    /// 检查用户是否已授权
    /// </summary>
    public class CheckUserAuthorityModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }
        /// <summary>
        /// 是否已经授权
        /// </summary>
        public bool IsAuth { get; set; }
    }
    /// <summary>
    /// 【检查用户是否已授权】返回
    /// </summary>
    public class CheckUserAuthorityResponse : ResponseModel<CheckUserAuthorityModel> { }
}