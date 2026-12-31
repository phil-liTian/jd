using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP
{
    /// <summary>
    /// 权限信息
    /// </summary>
    public class PermissionModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 站点ID
        /// </summary>
        public long SiteID { get; set; }

        /// <summary>
        /// 父权限ID
        /// </summary>
        public long? ParentID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 更新日期(数据同步依赖字段)
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PermissionModel()
        {
        }
    }
}