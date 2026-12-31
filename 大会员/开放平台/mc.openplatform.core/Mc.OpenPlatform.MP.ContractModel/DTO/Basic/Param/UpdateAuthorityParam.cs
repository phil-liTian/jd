using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [修改权限接口]参数
    /// </summary>
    public class UpdateAuthorityParam : BaseParam
    {
        /// <summary>
        /// 权限ID
        /// </summary>
        public long AuthID { get; set; }

        /// <summary>
        /// 权限分类ID
        /// </summary>
        public long ACID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string AuthName { get; set; }

        /// <summary>
        /// 接口名称(例：/coupon/getCoupon)
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// 接口描述
        /// </summary>
        public string APIDesc { get; set; }

        /// <summary>
        /// 是否重定向
        /// </summary>
        public bool IsRedirect { get; set; }
    }
}
