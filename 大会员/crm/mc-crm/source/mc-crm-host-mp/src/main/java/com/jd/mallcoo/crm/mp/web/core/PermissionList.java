package com.jd.mallcoo.crm.mp.web.core;

/**
 * @author gelian
 * @date 2020/9/29 16:37
 */
public class PermissionList {

    //region 系统-系统基础设置
    /**
     * 开发者账号列表
     */
    public static final String OPEN_CONFIG_LIST = "OpenConfigList";
    /**
     * 开发者账号新增/编辑
     */
    public static final String OPEN_CONFIG_EDIT = "OpenConfigEdit";
    /**
     * 短信通道配置列表
     */
    public static final String SMS_SENDER_CONFIG_LIST = "SmsSenderConfigList";
    /**
     * 短信通道新增/编辑
     */
    public static final String SMS_SENDER_CONFIG_EDIT = "SmsSenderConfigEdit";
    //endregion

    //region 系统-项目管理
    /**
     * 集团列表
     */
    public static final String GROUP_LIST = "GroupList";
    /**
     * 集团新增编辑
     */
    public static final String GROUP_EDIT = "GroupEdit";
    /**
     * 项目列表
     */
    public static final String PROJECT_LIST = "ProjectList";
    /**
     * 项目新增编辑
     */
    public static final String PROJECT_EDIT = "ProjectEdit";
    /**
     * 业务池列表
     */
    public static final String BUSINESS_POOL_LIST = "BusinessPoolList";
    /**
     * 会员池列表
     */
    public static final String MEMBER_POOL_LIST = "MemberPoolList";
    /**
     * 积分池列表
     */
    public static final String BONUS_POOL_LIST = "BonusPoolList";
    /**
     * 业务池编辑，只供内部用户、研发人员使用
     */
    public static final String BUSINESS_POOL_EDIT = "BusinessPoolEdit";
    /**
     * 业务池新增
     */
    public static final String BUSINESS_POOL_INSERT = "BusinessPoolInsert";

    //endregion

    //region 会员积分管理
    /**
     * 集团用户列表、详情
     */
    public static final String USER_LIST = "UserList";
    /**
     * 用户详情页（菜单用到）
     */
    public static final String USER_DETAIL = "UserDetail";
    /**
     * 集团用户列表导出
     */
    public static final String USER_LIST_EXPORT = "UserListExport";
    /**
     * 集团层会员列表
     */
    public static final String MEMBER_LIST = "MemberList";
    /**
     * 项目层会员列表
     */
    public static final String PROJECT_MEMBER_LIST = "ProjectMemberList";
    /**
     * 集团层会员列表导出
     */
    public static final String GROUP_MEMBER_LIST_EXPORT = "GroupMemberListExport";
    /**
     * 项目层会员列表导出
     */
    public static final String PROJECT_MEMBER_LIST_EXPORT = "ProjectMemberListExport";
    /**
     * 会员详情
     */
    public static final String MEMBER_DETAIL = "MemberDetail";
    /**
     * 会员降级进度列表
     */
    public static final String DEGRADE_PROGRESS_LIST = "DegradeProgressList";
    /**
     * 用户可用积分列表
     */
    public static final String USER_BONUS_LIST = "UserBonusList";
    /**
     * 用户可用积分列表导出
     */
    public static final String USER_BONUS_LIST_EXPORT = "UserBonusListExport";
    /**
     * 升降级记录列表
     */
    public static final String GRADE_RECORD_LIST = "GradeRecordList";
    /**
     * 升降级记录列表导出-集团层
     */
    public static final String GROUP_GRADE_RECORD_LIST_EXPORT = "GroupGradeRecordListExport";
    /**
     * 升降级记录列表导出-项目层
     */
    public static final String PROJECT_GRADE_RECORD_LIST_EXPORT = "ProjectGradeRecordListExport";
    /**
     * 积分变更记录列表
     */
    public static final String BONUS_HISTORY_USER_LIST = "BonusHistoryUserList";
    /**
     * 积分变更记录列表导出-集团层
     */
    public static final String GROUP_BONUS_HISTORY_USER_LIST_EXPORT = "GroupBonusHistoryUserListExport";
    /**
     * 积分变更记录列表导出-项目层
     */
    public static final String PROJECT_BONUS_HISTORY_USER_LIST_EXPORT = "ProjectBonusHistoryUserListExport";
    /**
     * 消费积分记录列表
     */
    public static final String CONS_BONUS_HISTORY_LIST = "ConsBonusHistoryList";
    /**
     * 消费积分记录列表导出-集团层
     */
    public static final String GROUP_CONS_BONUS_HISTORY_LIST_EXPORT = "GroupConsBonusHistoryListExport";
    /**
     * 消费积分记录列表导出-项目层
     */
    public static final String PROJECT_CONS_BONUS_HISTORY_LIST_EXPORT = "ProjectConsBonusHistoryListExport";
    /**
     * 退货退积分记录列表
     */
    public static final String RETURN_BONUS_HISTORY_LIST = "ReturnBonusHistoryList";
    /**
     * 项目退货退积分记录列表导出-项目层
     */
    public static final String PROJECT_RETURN_BONUS_HISTORY_LIST_EXPORT = "ProjectReturnBonusHistoryListExport";
    /**
     * 退货退积分记录列表导出-集团层
     */
    public static final String GROUP_RETURN_BONUS_HISTORY_LIST_EXPORT = "GroupReturnBonusHistoryListExport";
    /**
     * 客服台积分记录列表
     */
    public static final String CS_TICKET_BONUS_LIST = "CsTicketBonusList";
    /**
     * 客服台积分记录列表导出
     */
    public static final String CS_TICKET_BONUS_LIST_EXPORT = "CsTicketBonusListExport";
    /**
     * 异常积分审核列表
     */
    public static final String BONUS_HISTORY_USER_LIMIT_LIST = "BonusHistoryUserLimitList";
    /**
     * 异常积分审核列表导出
     */
    public static final String BONUS_HISTORY_USER_LIMIT_LIST_EXPORT = "BonusHistoryUserLimitListExport";
    /**
     * 新增会员
     */
    public static final String MEMBER_INSERT = "MemberInsert";
    /**
     * 新增会员（指定卡号）
     */
    public static final String MEMBER_INSERT_WITH_CARDNO = "MemberInsertWithCardNo";
    /**
     * 更新会员（编辑资料）
     */
    public static final String MEMBER_EDIT = "MemberEdit";
    /**
     * 用户冻结、解冻
     */
    public static final String USER_ENABLE_DISABLE = "UserEnableDisable";
    /**
     * 会员冻结、解冻
     */
    public static final String MEMBER_ENABLE_DISABLE = "MemberEnableDisable";
    /**
     * 会员冻结原因配置
     */
    public static final String MEMBER_FREEZE_REASON_CONFIG = "MemberFreezeReasonConfig";
    /**
     * 更换手机号
     */
    public static final String CHANGE_MOBILE = "ChangeMobile";
    /**
     * 录入消费积分
     */
    public static final String CONS_BONUS_HISTORY_INSERT = "ConsBonusHistoryInsert";
    /**
     * 编辑消费积分
     */
    public static final String CONS_BONUS_HISTORY_EDIT = "ConsBonusHistoryEdit";
    /**
     * 调整会员等级
     */
    public static final String MEMBER_CARD_CONFIG_LEVEL_EDIT = "MemberCardConfigLevelEdit";
    /**
     * 手动调整积分
     */
    public static final String USER_BONUS_EDIT = "UserBonusEdit";
    /**
     * 退货退积分操作
     */
    public static final String RETURN_COMMODITY_BONUS = "ReturnCommodityBonus";
    /**
     * 异常积分审核
     */
    public static final String BONUS_HISTORY_USER_LIMIT_AUDIT = "BonusHistoryUserLimitAudit";

    //endregion

    //region 会员积分规则管理
    /**
     * 会员池设置编辑
     */
    public static final String MEMBER_POOL_CONFIG_EDIT = "MemberPoolConfigEdit";
    /**
     * 会员卡等级列表
     */
    public static final String MEMBER_CARD_CONFIG_LIST = "MemberCardConfigList";
    /**
     * 会员卡等级新增、编辑
     */
    public static final String MEMBER_CARD_CONFIG_EDIT = "MemberCardConfigEdit";
    /**
     * 会员卡等级删除
     */
    public static final String MEMBER_CARD_CONFIG_DELETE = "MemberCardConfigDelete";
    /**
     * 会员池设置查询
     */
    public static final String MEMBER_POOL_CONFIG_VIEW = "MemberPoolConfigView";
    /**
     * 积分规则查询
     */
    public static final String BONUS_RULE_VIEW = "BonusRuleView";
    /**
     * 升降级规则列表
     */
    public static final String GRADE_CHANGE_RULE_LIST = "GradeChangeRuleList";
    /**
     * 升降级规则编辑
     */
    public static final String GRADE_CHANGE_RULE_EDIT = "GradeChangeRuleEdit";
    /**
     * 会员卡升降级预警规则列表
     */
    public static final String MEMBER_UP_DE_REMIND_SETTING_LIST = "MemberUpDeRemindSettingList";
    /**
     * 消费积分规则列表
     */
    public static final String BONUS_RULE_LIST = "BonusRuleList";
    /**
     * 积分配置
     */
    public static final String BONUS_CONFIG = "BonusConfig";
    /**
     * 积分清零规则
     */
    public static final String BONUS_CLEAR_RULE = "BonusClearRule";
    /**
     * 积分清零规则编辑
     */
    public static final String BONUS_CLEAR_RULE_EDIT = "BonusClearRuleEdit";
    /**
     * 积分上限管理
     */
    public static final String BONUS_LIMIT = "BonusLimit";
    /**
     * 积分上限管理编辑
     */
    public static final String BONUS_LIMIT_EDIT = "BonusLimitEdit";
    /**
     * 退货退积分规则
     */
    public static final String RETURN_BONUS_RULE = "ReturnBonusRule";
    /**
     * 消费积分规则编辑
     */
    public static final String BONUS_RULE_EDIT = "BonusRuleEdit";
    /**
     * 消费积分活动规则列表
     */
    public static final String BONUS_ACTIVITY_RULE_LIST = "BonusActivityRuleList";
    /**
     * 消费积分活动规则编辑
     */
    public static final String BONUS_ACTIVITY_RULE_EDIT = "BonusActivityRuleEdit";
    /**
     * 消费积分活动规则全局配置查询
     */
    public static final String BONUS_RULE_SETTING_VIEW = "BonusRuleSettingView";
    /**
     * 消费积分活动规则全局配置编辑
     */
    public static final String BONUS_RULE_SETTING_EDIT = "BonusRuleSettingEdit";
    //endregion

    //region 项目基础信息
    /**
     * 项目信息查看
     */
    public static final String PROJECT_VIEW = "ProjectView";
    /**
     * 业态列表
     */
    public static final String CATEGORY_LIST = "CategoryList";
    /**
     * 业态编辑
     */
    public static final String CATEGORY_EDIT = "CategoryEdit";
    /**
     * 业态删除
     */
    public static final String CATEGORY_DELETE = "CategoryDelete";
    /**
     * 业态批量导入
     */
    public static final String CATEGORY_IMPORT = "CategoryImport";
    /**
     * 商户列表
     */
    public static final String SHOP_LIST = "ShopList";
    /**
     * 商户编辑
     */
    public static final String SHOP_EDIT = "ShopEdit";
    /**
     * 商户删除
     */
    public static final String SHOP_DELETE = "ShopDelete";
    /**
     * 商户批量导入
     */
    public static final String SHOP_IMPORT = "ShopImport";
    /**
     * 商户列表导出
     */
    public static final String SHOP_EXPORT = "ShopListExport";
    /**
     * 商户同步
     */
    public static final String SHOP_SYNC = "ShopSync";
    /**
     * 业态列表导出
     */
    public static final String CATEGORY_EXPORT = "CategoryListExport";
    /**
     * 业态同步
     */
    public static final String CATEGORY_SYNC = "CategorySync";
    //endregion

    /// 分隔线

    //region 其他权限
    /**
     * 手机号变更记录列表
     */
    public static final String CHANGE_MOBILE_HISTORY_LIST = "ChangeMobileHistoryList";
    //endregion

    //region 下载中心
    /**
     * 下载中心
     */
    public static final String DOWNLOAD_LIST = "DownloadList";
    //endregion

    /**
     * 积分对账单生成
     */
    public static final String BONUS_STATEMENT_EDIT = "BonusStatementEdit";
    /**
     * 积分对账单生成记录查看/下载
     */
    public static final String BONUS_STATEMENT_LIST = "BonusStatementList";
    /**
     * 积分清零预计算生成
     */
    public static final String BONUS_PRE_CLEARING_EDIT = "BonusPreClearingEdit";
    /**
     * 积分清零预计算记录查看/下载
     */
    public static final String BONUS_PRE_CLEARING_LIST = "BonusPreClearingList";

    /**
     * 积分作废
     */
    public static final String BONUS_DISCARD = "BonusDiscard";

    /**
     * 操作日志列表
     */
    public static final String OP_LOG_LIST = "OpLogList";

    /**
     * 会员资料字段配置编辑
     */
    public static final String USER_INFO_FIELD_SETTING = "UserInfoFieldSetting";

    /**
     * 用户资料字段配置列表
     */
    public static final String USER_INFO_FIELD_SETTING_LIST = "UserInfoFieldSettingList";

    /**
     * 短信验证码列表
     */
    public static final String SMS_CODE_LIST = "SmsCodeList";

    /**
     * 生产用户预清零记录报表
     */
    public static final String USER_PRE_CLEAR_BONUS = "UserPreClearBonus";

    /**
     * 用户积分清零预计算报表列表
     */
    public static final String USER_PRE_CLEAR_BONUS_LIST = "UserpreclearbonusList";

    /**
     * 会员降级进度列表导出
     */
    public static final String DEGRADE_PROGRESS_LIST_EXPORT = "DegradeProgressListExport";

    /**
     * 高级配置
     */
    public static final String BONUS_ADANCED_SETTING = "BonusAdancedSetting";

    /**
     * 降级白名单
     */
    public static final String GRADE_WHITE_LIST = "GradeWhiteList";

    /**
     * 降级白名单
     */
    public static final String GRADE_WHITE_EXPORT = "GradeWhiteExport";
    /**
     * 降级白名单编辑
     */
    public static final String GRADE_WHITE_LIST_EDIT = "GradeWhiteListEdit";


    //region 积分结算功能的权限
    /**
     * 结算单元列表
     */
    public static final String STATEMENT_UNIT_LIST = "StatementUnitList";
    /**
     * 结算单元编辑
     */
    public static final String STATEMENT_UNIT_EDIT = "StatementUnitEdit";
    /**
     * 结算单元删除
     */
    public static final String STATEMENT_UNIT_DELETE = "StatementUnitDelete";
    /**
     *积分结算单列表
     */
    public static final String BONUS_STATEMENT_LIST_BS = "BonusStatementList_BS";
    /**
     * 积分结算单重算
     */
    public static final String BONUS_STATEMENT_REC = "BonusStatementRec";
    /**
     * 积分结算单导出下载
     */
    public static final String BONUS_STATEMENT_EXPORT = "BonusStatementExport";
    /**
     * 全局配置编辑
     */
    public static final String BONUS_STATEMENT_GLOBAL_CONFIG_EDIT = "BonusStatementGlobalConfigEdit";
    /**
     * 全局配置展示
     */
    public static final String BONUS_STATEMENT_GLOBAL_CONFIG_VIEW = "BonusStatementGlobalConfigView";
    /**
     * 分摊比例列表(目前仅前端使用)
     */
    public static final String BONUS_STATEMENT_RATE_CONFIG_LIST = "BonusStatementRateConfigList";
    /**
     * 分摊比例编辑
     */
    public static final String BONUS_STATEMENT_RATE_CONFIG_EDIT = "BonusStatementRateConfigEdit";
    //endregion

    //region 会员客服台权限

    /**
     * 会员客服台配置
     */
    public static final String MSD_CONFIG = "MemberServiceDeskConfig";

    /**
     * 会员客服台查询
     */
    public static final String MSD_SHOW = "MemberServiceDeskShow";

    /**
     * 会员客服台操作
     */
    public static final String MSD_OP = "MemberServiceDeskOp";

    //endregion
}
