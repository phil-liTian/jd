using Mc.Custom.Entity;
using Mc.Custom.Enum.InnerAuth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.XCWY
{
    public class OrgModel
    {
        /// <summary>
        /// 外部组织编号
        /// </summary>
        [SubDisplayName("外部组织编号", 1)]
        public string OrgID { get; set; }

        /// <summary>
        /// 外部组织编名称
        /// </summary>
        [SubDisplayName("外部组织编名称", 2)]
        public string OrgName { get; set; }

        /// <summary>
        /// 组织层级
        /// </summary>
        [SubDisplayName("组织层级", 3)]
        public string OrgLevel { get; set; }
        /// <summary>
        /// 商场ID 
        /// </summary>
        [SubDisplayName("所属商场(通过用;隔开，例：10000;20001)", 4)]
        public string MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        [SubDisplayName("商场名称", 5)]
        public string MallName { get; set; }
    }
    public class ErrorOrgModel
    {
        /// <summary>
        /// 行号
        /// </summary>
        public long  LineNum { get; set; }
        /// <summary>
        /// 外部组织编号
        /// </summary>
        public string OrgID { get; set; }

        /// <summary>
        /// 错误
        /// </summary>
        public string ErrMsg { get; set; }
    }

   
}