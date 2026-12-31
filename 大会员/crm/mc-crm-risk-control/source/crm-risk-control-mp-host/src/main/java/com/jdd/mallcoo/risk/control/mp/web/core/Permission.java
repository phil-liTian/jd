package com.jdd.mallcoo.risk.control.mp.web.core;

/**
 * 权限声明
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public class Permission {
    /**
     * 编辑积分上限规则
     */
    public static final String BONUS_LIMIT_EDIT = "BonusLimitEdit";


    /**
     * 工作台
     */
    public static final String WORKSPACE = "RCWorkspace";

    /**
     * 异常用户审核列表
     */
    public static final String RISK_USER_AUDIT_LIST = "RiskUserAuditList";

    /**
     * 异常用户审核（列表+审核操作）
     */
    public static final String RISK_USER_AUDIT = "RiskUserAudit";

    /**
     * 风控规则管理，用于控制基础设置、异常积分规则列表、异常用户规则列表
     */
    public static final String RISK_RULE_MANAGE = "RiskRuleManage";

    /**
     * 风控规则 - 编辑基础设置
     */
    public static final String RISK_RULE_BASE_SETTING_EDIT = "RiskRuleBaseSettingEdit";

    /**
     * 风控规则 - 编辑异常积分规则
     */
    public static final String RISK_BONUS_RULE_EDIT = "RiskBonusRuleEdit";

    /**
     * 风控规则 - 删除异常积分规则
     */
    public static final String RISK_BONUS_RULE_DELETE = "RiskBonusRuleDelete";

    /**
     * 特殊名单用户管理列表
     */
    public static final String RISK_USER_RECORD_LIST = "RiskUserRecordList";

    /**
     * 特殊名单用户管理列表导出
     */
    public static final String RISK_USER_RECORD_EXPORT = "RiskUserRecordExport";

    /**
     * 特殊名单用户 - 编辑
     */
    public static final String RISK_USER_RECORD_EDIT = "RiskUserRecordEdit";

    /**
     * 黑名单子规则编辑
     */
    public static final String RISK_BLACKLIST_RULE_EDIT = "RiskBlacklistRuleEdit";

    /**
     * 黑名单子规则列表
     */
    public static final String RISK_BLACKLIST_RULE_LIST= "RiskBlacklistRuleList";

    /**
     * 黑名单子规则-批量操作
     */
    public  static  final  String RISK_BLACKLIST_RULE_IMPORT ="RiskBlacklistRuleImport";
}
