using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Incentive.MP.WebSite.Core
{
    /// <summary>
    /// 满赠的权限
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 满赠列表
        /// </summary>
        Incentive_List,

        /// <summary>
        /// 满赠编辑
        /// </summary>
        Incentive_Edit,

        /// <summary>
        /// 满赠生成二维码
        /// </summary>
        Incentive_CreateQrCode,

        /// <summary>
        /// 满赠删除
        /// </summary>
        Incentive_Del,

        /// <summary>
        /// 满赠参与记录
        /// </summary>
        Incentive_JoinRecord,

        /// <summary>
        /// 满赠参与记录导出
        /// </summary>
        Incentive_JoinRecordExport,

        /// <summary>
        /// 满赠参与记录补赠
        /// </summary>
        Incentive_RepairGift,

        /// <summary>
        /// 额外参与机会记录
        /// </summary>
        ExtraChance_List,

        /// <summary>
        /// 集团满赠列表
        /// </summary>
        Group_Incentive_List,
        /// <summary>
        /// 满赠参与记录
        /// </summary>
        Group_Incentive_JoinRecord,
        /// <summary>
        /// 集团满赠编辑
        /// </summary>
        Group_Incentive_Edit,
        /// <summary>
        /// 集团额外参与机会记录
        /// </summary>
        Group_ExtraChance_List,
        /// <summary>
        /// 集团满赠删除
        /// </summary>
        Group_Incentive_Del,

        /// <summary>
        /// 集团满赠参与记录导出
        /// </summary>
        Group_Incentive_JoinRecordExport,

        /// <summary>
        /// 集团满赠参与记录补赠
        /// </summary>
        Group_Incentive_RepairGift,
    }
}