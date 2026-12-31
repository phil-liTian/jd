using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 会员列表
        /// </summary>
        MallMemberList,
        /// <summary>
        /// 会员编辑
        /// </summary>
        MallMemberEdit,
        /// <summary>
        /// 会员详情
        /// </summary>
        MallMemberDetail,
        /// <summary>
        /// 会员卡列表
        /// </summary>
        MemberCardList,
        /// <summary>
        /// 会员卡编辑
        /// </summary>
        MemberCardEdit,
        /// <summary>
        /// 会员特权
        /// </summary>
        MemberPrivilege,
        /// <summary>
        /// 会员特权编辑
        /// </summary>
        MemberPrivilegeEdit,
        /// <summary>
        /// 会员权益 - 页面装修
        /// </summary>
        MemberPrivilegeStyle,
        /// <summary>
        /// 会员权益 - 页面装修编辑
        /// </summary>
        MemberPrivilegeStyleEdit,

        /// <summary>
        /// 用户字段配配置列表
        /// </summary>
        MallCardSettingList,
        /// <summary>
        /// 用户字段配配置编辑
        /// </summary>
        MallCardSettingEdit,

        /// <summary>
        /// 升降级记录列表
        /// </summary>
        GradeRecordList,
        /// <summary>
        /// 升降级规则列表
        /// </summary>
        GradeChangeRuleList,
        /// <summary>
        /// 升降级规则编辑
        /// </summary>
        GradeChangeRuleEdit,


        /// <summary>
        /// 活跃积分规则列表
        /// </summary>
        ActiveBonusRuleList,
        /// <summary>
        /// 活跃积分规则编辑
        /// </summary>
        ActiveBonusRuleEdit,
        /// <summary>
        /// 消费积分活动规则列表
        /// </summary>
        MBonusActivityRuleList,
        /// <summary>
        /// 消费积分活动规则编辑
        /// </summary>
        MBonusActivityRuleEdit,
        /// <summary>
        /// 会员积分历史列表
        /// </summary>
        BonusHistoryUserList,
        /// <summary>
        /// 调整会员积分
        /// </summary>
        BonusHistoryUserEdit,
        /// <summary>
        /// 消费积分
        /// </summary>
        ConsBonusHistory,
        /// <summary>
        /// 消费积分编辑
        /// </summary>
        ConsBonusHistoryEdit,
        /// <summary>
        /// 积分上限管理
        /// </summary>
        BonusLimit,
        /// <summary>
        /// 积分上限管理编辑
        /// </summary>
        BonusLimitEdit,
        /// <summary>
        /// 签到积分规则
        /// </summary>
        CheckinActivityList,
        /// <summary>
        /// 签到积分规则编辑
        /// </summary>
        CheckinActivityEdit,
        /// <summary>
        /// 签到记录列表
        /// </summary>
        CheckInRecordList,
        /// <summary>
        /// 积分清零规则
        /// </summary>
        BonusClearRule,
        /// <summary>
        /// 积分清零规则编辑
        /// </summary>
        BonusClearRuleEdit,
        /// <summary>
        /// 退货退积分规则
        /// </summary>
        ReturnBonusRule,
        /// <summary>
        /// 退积分历史记录列表
        /// </summary>
        ReturnBonusHistoryList,
        /// <summary>
        /// 退货退积分操作
        /// </summary>
        ReturnCommodityBonus,
        /// <summary>
        /// 用户列表
        /// </summary>
        UserList,
        /// <summary>
        /// 用户编辑
        /// </summary>
        UserEdit,
        /// <summary>
        /// 短信明细列表
        /// </summary>
        SMSVCodeList,
        /// <summary>
        /// 小票拍照积分列表
        /// </summary>
        PosTicketBonusList,
        /// <summary>
        /// 小票拍照积分编辑
        /// </summary>
        PosTicketBonusEdit,
        /// <summary>
        /// 线下会员列表
        /// </summary>
        OffLineUserList,
        /// <summary>
        /// 线下会员编辑
        /// </summary>
        OffLineUserEdit,
        /// <summary>
        /// 异步开卡列表
        /// </summary>
        AddMemberList,
        /// <summary>
        /// 异步开卡编辑
        /// </summary>
        AddMemberEdit,

        /// <summary>
        /// 下载列表
        /// </summary>
        ExportExcelList,
        /// <summary>
        /// 积分配置
        /// </summary>
        BonusConfig,
        /// <summary>
        /// 手机号变更记录列表
        /// </summary>
        ChangeMobileHistoryList,
        /// <summary>
        /// 更换手机号
        /// </summary>
        ChangeMobileHistoryEdit,
        /// <summary>
        /// 消费积分规则列表
        /// </summary>
        MBonusRuleList,
        /// <summary>
        /// 消费积分规则编辑
        /// </summary>
        MBonusRuleEdit,
        /// <summary>
        /// 口碑会员卡配置
        /// </summary>
        AliPayMemberCardConfig,
        /// <summary>
        /// 口碑会员卡配置编辑
        /// </summary>
        AliPayMemberCardConfigEdit,
        /// <summary>
        /// 异常积分
        /// </summary>
        AnomalousBonus,
        /// <summary>
        /// 会员标签列表
        /// </summary>
        MemberTagList,
        /// <summary>
        /// 会员标签编辑
        /// </summary>
        MemberTagEdit,

        /// <summary>
        /// 会员列表导出Excel
        /// </summary>
        MallMemberListExcel,
        /// <summary>
        /// 消费积分记录导出Excel
        /// </summary>
        ConsBonusHistoryExcel,
        /// <summary>
        /// 积分历史列表导出Excel
        /// </summary>
        BonusHistoryUserListExcel,
        /// <summary>
        /// 用户列表导出Excel
        /// </summary>
        UserListExcel,
        /// <summary>
        /// 客服台积分列表导出Excel
        /// </summary>
        CsTicketBonusListExcel,
        /// <summary>
        /// 拍照积分列表导出Excel
        /// </summary>
        PosTicketBonusListExcel,
        /// <summary>
        /// 退货退积分记录列表导出Excel
        /// </summary>
        ReturnBonusHistoryListExcel,
        /// <summary>
        /// 客服台会员管理
        /// </summary>
        CsTicketMallMember,
        /// <summary>
        /// 拍照积分快捷回复列表
        /// </summary>
        PosTicketQuickReplyList,
        /// <summary>
        /// 拍照积分快捷回复编辑
        /// </summary>
        PosTicketQuickReplyEdit,
        /// <summary>
        /// 批量打标签
        /// </summary>
        MemberBatchUploadTag,
        /// <summary>Mp用户中心运营工具 </summary>
        MemberBatchUploadTagManage,
        /// <summary>
        /// 批量开卡导入
        /// </summary>
        MemberBatchUploadOpenCard,
        /// <summary>
        /// 批量修改会员信息导入
        /// </summary>
        MemberBatchUploadUpdateMember,
        /// <summary>
        /// 批量调整等级导入
        /// </summary>
        MemberBatchUploadUpdateLevel,
        /// <summary>
        /// 支付宝付费会员列表
        /// </summary>
        AliPayVipMemberList,
        /// <summary>
        /// 用户详情
        /// </summary>
        UserInfoDetail,
        /// <summary>
        /// 高级积分配置
        /// </summary>
        AdvancedBonusConfig,

        /// <summary>
        /// 敏感数据导出
        /// </summary>
        SensitiveDataExport,
        #region OutSource
        /// <summary>
        /// 猫酷众包-小票审核工作台
        /// </summary>
        McReceiptVerifyPlatform,
        /// <summary>
        /// 猫酷众包-小票审核监控台
        /// </summary>
        McReceiptVerifyMonitor,
        /// <summary>
        /// 小票审核
        /// </summary>
        McReceiptVerify,
        /// <summary>
        /// 小票复审核
        /// </summary>
        McReReceiptVerify,
        /// <summary>
        ///猫酷众包-小票拍照积分列表
        /// </summary>
        McPosTicketBonusList,
        /// <summary>
        ///猫酷众包-小票拍照积分编辑
        /// </summary>
        McPosTicketBonusEdit,
        /// <summary>
        /// 拍照积分列表导出Excel
        /// </summary>
        McPosTicketBonusListExcel,
        /// <summary>
        /// 猫酷众包-小票审核列表
        /// </summary>
        McReceiptVerifyRecordList,
        /// <summary>
        /// 猫酷众包-小票审核列表-查看全部
        /// </summary>
        McRVRListAll,
        /// <summary>
        /// 猫酷众包-小票审核列表-操作
        /// </summary>
        McRVRListEdit,
        /// <summary>
        /// 猫酷众包-小票审核列表导出Excel
        /// </summary>
        McReceiptVerifyRecordListExcel,
        /// <summary>
        /// 小票重新审核
        /// </summary>
        McAgainReceiptVerify,
        /// <summary>
        /// 会员等级变更记录列表导出Excel
        /// </summary>
        GradeRecordListExcel,
        /// <summary>
        /// 猫酷众包-小票规则配置-平台层
        /// </summary>
        McReceiptVerifyRuleConfig,
        /// <summary>
        /// 猫酷众包-小票规则配置-商场层
        /// </summary>
        McRVMallRuleConfig,
        /// <summary>
        /// 猫酷众包-小票规则配置列表-商场层
        /// </summary>
        McRVMallRuleConfigList,
        /// <summary>
        /// 猫酷众包-小票规则配置-商户层
        /// </summary>
        McRVShopRuleConfig,
        /// <summary>
        /// 猫酷众包-小票规则配置列表-商户层
        /// </summary>
        McRVShopRuleConfigList,
        /// <summary>
        /// 猫酷众包-审核人员列表
        /// </summary>
        McReceiptPersonnelList,
        /// <summary>
        /// 猫酷众包-审核人员编辑
        /// </summary>
        McReceiptPersonnelEdit,
        /// <summary>
        /// 猫酷众包-商场分组列表
        /// </summary>
        McRVMallGroupingList,
        /// <summary>
        /// 猫酷众包-商场分组编辑
        /// </summary>
        McRVMallGroupingEdit,
        /// <summary>
        /// 猫酷众包-批量导入功能
        /// </summary>
        McBatchUpload,
        /// <summary>
        /// 猫酷众包-商户规则批量导出功能
        /// </summary>
        McRVShopRuleExport,
        /// <summary>
        /// 猫酷众包-小票指派商场审核
        /// </summary>
        McRVAssignMallApprove,
        /// <summary>
        /// 猫酷众包-小票优先审核
        /// </summary>
        McRVFirstApprove,
        #endregion

        /// <summary>
        /// 集团签到限制
        /// </summary>
        GroupCheckinLimit,
        /// <summary>
        /// 注销用户列表
        /// </summary>
        LoginOffUserList,
        /// <summary>
        /// 小票跳过审核
        /// </summary>
        McJumpOverReceiptVerify,
        /// <summary>
        /// 小票异常订单处理
        /// </summary>
        McErrorReceiptVerify,
        /// <summary>
        /// 会员冻结/解冻
        /// </summary>
        MemberModifyState,
        /// <summary>
        /// 用户冻结/解冻
        /// </summary>
        UserModifyState,
        /// <summary>
        /// 调整会员等级
        /// </summary>
        ChangeMemberGrade,
        /// <summary>
        /// 拍照积分介入审核
        /// </summary>
        PosTicketBonusInterveneApprove,
        /// <summary>
        /// 拍照积分重置众包
        /// </summary>
        PosTicketBonusResetReceiptVerify,
        /// <summary>
        /// 猫酷众包-小票强制审核
        /// </summary>
        McRVForceApproved,
        /// <summary>
        /// 消费积分审计-任务编辑
        /// </summary>
        ConsumeBonusAuditTaskEdit,
        /// <summary>
        /// 消费积分审计-任务列表
        /// </summary>
        ConsumeBonusAuditTaskList,
        /// <summary>
        /// 消费积分审计
        /// </summary>
        ConsumeBonusAudit,
        /// <summary>
        /// 消费积分审计-审计记录列表
        /// </summary>
        ConsumeBonusAuditRecordList,
        /// <summary>
        /// 消费积分审计-审计记录列表导出
        /// </summary>
        ConsumeBonusAuditRecordListExcel,
        /// <summary>
        /// 消费积分审计-补充错误类型编辑
        /// </summary>
        ConsBonusAuditErrorTypeEdit,
        /// <summary>
        /// 积分清零配置
        /// </summary>
        BonusClearConfig,
        /// <summary>
        /// 商户识别模版列表
        /// </summary>
        OCRTemplateList,
        /// <summary>
        /// 商场识别模版批量上传
        /// </summary>
        OCRTemplateBatchUpload,
        /// <summary>
        /// 商场识别模版导出
        /// </summary>
        OCRTemplateExport,
        /// <summary>
        /// 商户识别模版编辑
        /// </summary>
        OCRTemplateEdit,
        /// <summary>
        /// 商户识别模版删除
        /// </summary>
        OCRTemplateRemove,
        /// <summary>
        /// 客服台用户管理
        /// </summary>
        CsTicketMallUser,
        /// <summary>
        /// 小票识别结果明细列表
        /// </summary>
        OCRDiscernResultList,
        /// <summary>
        /// 小票识别结果明细导出
        /// </summary>
        OCRDiscernResultExport,
        /// <summary>
        /// 客服台积分编辑
        /// </summary>
        CsTicketBonusEdit,
        /// <summary>
        /// 客服台积分列表
        /// </summary>
        CsTicketBonusList,
        /// <summary>
        /// 猫酷众包-小票抽样复审编辑
        /// </summary>
        RVReceiptSampleReVerifyEdit,
        /// <summary>
        /// 商场SaaS-小票规则配置-商场层
        /// </summary>
        ReceiptMallRuleConfig,
        /// <summary>
        /// 商场SaaS-小票规则配置-商户层
        /// </summary>
        ReceiptShopRuleConfig,
        /// <summary>
        /// 商场SaaS-小票规则配置列表-商户层
        /// </summary>
        ReceiptShopRuleConfigList,
        /// <summary>
        /// 商场SaaS-小票抽样复审编辑
        /// </summary>
        ReceiptSampleReVerifyEdit,
        /// <summary>
        /// 商场SaaS-商户规则批量导入功能
        /// </summary>
        ReceiptShopRuleUpload,
        /// <summary>
        /// 商场SaaS-商户规则批量导出功能
        /// </summary>
        ReceiptShopRuleExport,
        /// <summary>
        /// CRM-集团列表
        /// </summary>
        CRMGroupList,
        /// <summary>
        /// CRM-项目列表
        /// </summary>
        CRMMallList,
        /// <summary>
        /// 注销会员
        /// </summary>
        LoginOffMallCard,

        /// <summary>
        /// CRM1.0 升级 crm3.0 列表
        /// </summary>
        CrmOneUpgradeThreeList,

        /// <summary>
        /// CRM1.0 升级 crm3.0 详情
        /// </summary>
        CrmOneUpgradeThreeDetail,

        /// <summary>
        /// CRM2.0 升级 crm3.0 列表
        /// </summary>
        CrmTwoUpgradeThreeList,

        /// <summary>
        /// CRM2.0 升级 crm3.0 详情
        /// </summary>
        CrmTwoUpgradeThreeDetail,

        /// <summary>
        /// 签到商场定位限制
        /// </summary>
        CheckinPositionLimit,

        /// <summary>
        /// 会员客服台配置
        /// </summary>
        MemberServiceDeskConfig,

        /// <summary>
        /// 会员客服台查询
        /// </summary>
        MemberServiceDeskShow,

        /// <summary>
        /// 会员客服台操作
        /// </summary>
        MemberServiceDeskOp,
        /// <summary>
        /// 美团点评会员卡配置
        /// </summary>
        MeiTuanMemberCardConfig,
        /// <summary>
        /// 美团点评会员卡配置编辑
        /// </summary>
        MeiTuanMemberCardConfigEdit,

        /// <summary>
        /// 用户黑名单拦截记录
        /// </summary>
        RiskInterceptRecord,

        /// <summary>
        /// 预设积分备注配置
        /// </summary>
        BonusRemarkConfig,

        /// <summary>
        /// 风控中心处置配置
        /// </summary>
        UserRiskCenterDisposeConfig,

        /// <summary>
        /// 小票模板管理
        /// </summary>
        ReceiptTemplateList,
        /// <summary>
        /// 作废原因配置
        /// </summary>
        BonusDiscardReasonConfig,
        /// <summary>
        /// 客服台积分强制积分（跳过POS验真结果拦截，离线二维码小票场景）
        /// </summary>
        CsTicketBonusForce,
        /// <summary>
        /// 消费积分核查列表
        /// </summary>
        ConsumeBonusCheckList,
        /// <summary>
        /// 消费积分核查操作（通过/退货/作废/重置）
        /// </summary>
        ConsumeBonusCheckOperate,
        /// <summary>
        /// 猫管家代传拍照积分（店员代传登记链路）
        /// </summary>
        MgAddPosTicket,

        /// <summary>
        /// 验证码查看历史记录
        /// </summary>
        SMSVCodeViewLogList,
        /// <summary>
        /// 研发配置。放在枚举末尾，避免插入中间改变已有权限的整数值。
        /// </summary>
        DevConfig
    }
}
