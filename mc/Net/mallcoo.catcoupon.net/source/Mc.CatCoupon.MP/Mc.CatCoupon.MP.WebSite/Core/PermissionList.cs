using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.CatCoupon.MP.WebSite.Core
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 券明细列表
        /// </summary>
        cv_VoucherDetailsList,

        /// <summary>
        /// 第三方券列表
        /// </summary>
        cv_ThirdPartyVCodeList,

        /// <summary>
        /// 券查询列表
        /// </summary>
        cv_CouponList,

        /// <summary>
        /// 券核销
        /// </summary>
        cv_CardVoucherVerification,

        /// <summary>
        /// 券新增/编辑
        /// </summary>
        cv_CouponEdit,

        /// <summary>
        /// 投放渠道列表
        /// </summary>
        cv_PutInChannelList,

        /// <summary>
        /// 投放渠道新增/编辑
        /// </summary>
        cv_PutInChannelEdit,

        /// <summary>
        /// 主动发券编辑(新增主动发券、导出、修改投放量、修改每人最多领取、更改商场用户)
        /// </summary>
        cv_OfflineEdit,

        /// <summary>
        /// 主动发券列表
        /// </summary>
        cv_OfflineList,

        /// <summary>
        /// 后台发券列表
        /// </summary>
        cv_MPPutInCouponList,

        /// <summary>
        /// 后台发券编辑
        /// </summary>
        cv_MPPutInCouponEdit,

        /// <summary>
        /// 券库存投放渠道
        /// </summary>
        cv_CouponPutInChannel,

        #region 二维码

        /// <summary>
        /// 小票列表
        /// </summary>
        cv_QRCodeList,

        /// <summary>
        /// 小票编辑(新增、编辑、设置模版、修改模版、下载二维码)
        /// </summary>
        cv_QRCodeEdit,

        /// <summary>
        /// 小票删除
        /// </summary>
        cv_QRCodeDel,

        #endregion

        #region 撤销核销

        /// <summary>
        /// 撤销核销
        /// </summary>
        cv_CancelWriteOff,

        /// <summary>
        /// 撤销核销列表 
        /// </summary>
        cv_CancelList,

        /// <summary>
        /// 卡券状态变更信息列表
        /// </summary>
        cv_StateChangeList,

        /// <summary>
        /// 撤销核销列表导出
        /// </summary>
        cv_CancelListExport,

        #endregion

        #region 猫管家发券

        /// <summary>
        /// 猫管家发券列表
        /// </summary>
        cv_CatSendVoucherList,

        /// <summary>
        /// 猫管家发券编辑(修改库存、修改发券人、新增发券)
        /// </summary>
        cv_CatSendVoucherEdit,

        /// <summary>
        /// 猫管家发券导出
        /// </summary>
        cv_CatSendVoucherExport,

        /// <summary>
        /// 发券记录
        /// </summary>
        cv_SendVoucherRecord,

        /// <summary>
        /// 发券记录导出
        /// </summary>
        cv_SendVoucherRecordExport,

        /// <summary>
        /// 长效二维码时效设置
        /// </summary>
        cv_QrCodeDays,

        /// <summary>
        /// 操作记录
        /// </summary>
        cv_OperationRecord,

        /// <summary>
        /// 操作记录导出
        /// </summary>
        cv_OperationRecordExport,

        #endregion

        #region 猫管家菜单管理

        /// <summary>
        /// 猫管家菜单管理
        /// </summary>
        cv_CatMenuList,

        /// <summary>
        /// 猫管家菜单分组管理
        /// </summary>
        cv_CatMenuGroupList,

        #endregion

        #region 功能隐藏相关权限点
        /// <summary>
        /// 扫码核销组件隐藏
        /// </summary>
        cv_CatScanButtonHide,

        /// <summary>
        /// 签到组件隐藏
        /// </summary>
        cv_CatSignInButtonHide,

        /// <summary>
        /// 记录组件隐藏
        /// </summary>
        cv_CatRecordButtonHide,
        #endregion
    }
}