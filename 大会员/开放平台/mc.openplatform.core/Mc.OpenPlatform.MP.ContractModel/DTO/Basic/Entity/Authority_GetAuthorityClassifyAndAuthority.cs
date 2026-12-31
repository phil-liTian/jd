using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 权限实体[获取所有权限分类与权限接口专用]
    /// </summary>
    public class Authority_GetAuthorityClassifyAndAuthority
    {
        /// <summary>
        /// 权限ID
        /// </summary>
        public long AuthID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string AuthName { get; set; }

        /// <summary>
        /// 接口名称(例：/coupon/getCoupon)
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// 权限名称描述
        /// </summary>
        public string APIDesc { get; set; }

        /// <summary>
        /// 是否重定向
        /// </summary>
        public bool IsRedirect { get; set; }
    }
}
