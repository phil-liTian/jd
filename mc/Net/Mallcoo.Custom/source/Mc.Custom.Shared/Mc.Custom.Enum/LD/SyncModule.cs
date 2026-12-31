using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.LD
{
    public enum SyncModule
    {
        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 1,


        /// <summary>
        /// 货号
        /// </summary>
        [Description("货号")]
        ItemNo = 2,

        /// <summary>
        /// 业态
        /// </summary>
        [Description("业态")]
        CommercialType = 3,

        /// <summary>
        /// 销售数据
        /// </summary>
        [Description("销售数据")]
        SaleData = 4,

        /// <summary>
        /// 项目数据
        /// </summary>
        [Description("项目数据")]
        ProjectData = 5,

        /// <summary>
        /// 项目数据
        /// </summary>
        [Description("组织机构数据")]
        OriganizationData = 6,
        /// <summary>
        /// 员工数据
        /// </summary>
        [Description("员工数据")]
        EmployeeData = 7,
        /// <summary>
        /// 岗位数据
        /// </summary>
        [Description("岗位数据")]
        PositionData = 8,

        /// <summary>
        /// 关系数据
        /// </summary>
        [Description("关系数据")]
        EmployeeRelationShipData = 9,
        
    }

    public enum SyncDest
    {
        /// <summary>
        /// 私有CRM
        /// </summary>
        [Description("私有CRM")]
        PrivateCRM = 0,
        /// <summary>
        /// 线上CRM
        /// </summary>
        [Description("线上CRM")]
        OnlineCRM = 1,
        /// <summary>
        /// 线下CRM
        /// </summary>
        [Description("线下CRM")]
        OfflineCRM = 2
    }


    public enum SyncType
    {
        [Description("商户")]
        Shop = 0,

        [Description("销售数据")]
        SalesData = 1
    }

    public enum SyncStatus
    {
        [Description("失败")]
        Fail = 0,

        [Description("成功")]
        Success = 1,

        [Description("重新同步中")]
        Doing = 2,
    }
}
