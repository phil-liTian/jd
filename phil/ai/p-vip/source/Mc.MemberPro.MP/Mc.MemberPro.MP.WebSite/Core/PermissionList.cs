using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Core
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 测试权限
        /// </summary>
        Test,

        #region 付费会员
        /// <summary>
        /// 付费会员列表
        /// </summary>
        MemberPlusList,
        /// <summary>
        /// 付费会员编辑
        /// </summary>
        MemberPlusEdit,

        /// <summary>
        /// 付费会员列表导出
        /// </summary>
        MemberPlusExport,
        #endregion

        #region 付费会员配置
        /// <summary>
        /// 付费会员基础配置
        /// </summary>
        MemberPlusConfigEdit,
        /// <summary>
        /// 付费会员高级配置
        /// </summary>
        MemberPlusConfigEditEx,
        #endregion

        #region 付费会员价格规格

        /// <summary>
        /// 付费会员价格规格列表
        /// </summary>
        MemberPlusPriceSpecList,

        /// <summary>
        /// 付费会员价格规格编辑
        /// </summary>
        MemberPlusPriceSpecEdit,
        #endregion

        #region 付费会员订单
        /// <summary>
        /// 付费会员订单
        /// </summary>
        MemberPlusOrderList,
        #endregion

        #region 付费会员权益
        /// <summary>
        /// 付费会员权益列表
        /// </summary>
        MemberPlusPrivilegeList,
        /// <summary>
        /// 付费会员权益编辑
        /// </summary>
        MemberPlusPrivilegeEdit,
        /// <summary>
        /// 付费会员权益发放记录
        /// </summary>
        PrivilegeGrantRecord,
        #endregion

        #region  付费会员兑换码

        /// <summary>
        /// 付费会员兑换码列表
        /// </summary>
        MemberPlusRedeemCodeList,

        /// <summary>
        /// 付费会员兑换码编辑
        /// </summary>
        MemberPlusRedeemCodeEdit,

        /// <summary>
        /// 付费会员兑换码明细列表
        /// </summary>
        MemberPlusRedeemCodeDetailList,

        #endregion

        #region 付费会员卡级

        /// <summary>
        /// 付费会员卡等级列表
        /// </summary>
        MemberPlusCardLevelList,

        /// <summary>
        /// 付费会员卡等级编辑
        /// </summary>
        MemberPlusCardLevelEdit,


        #endregion

        #region 付费会员退款
        /// <summary>
        /// 付费会员退单列表
        /// </summary>
        OrderRefundList,

        /// <summary>
        /// 付费会员退单操作
        /// </summary>
        OrderRefundEdit,

        /// <summary>
        /// 付费会员审核操作
        /// </summary>
        OrderRefundAudit,
        #endregion

        #region 券优惠

        /// <summary>
        /// 券优惠配置
        /// </summary>
        ConfigRightManage,
        #endregion
    }
}