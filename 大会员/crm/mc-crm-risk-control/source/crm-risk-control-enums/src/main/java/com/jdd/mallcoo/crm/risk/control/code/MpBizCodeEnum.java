package com.jdd.mallcoo.crm.risk.control.code;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public enum MpBizCodeEnum {
    RISK_SETTING_NOT_EXIST(1001, "风控基础设置不存在"),
    RISK_BONUS_RULE_NOT_EXIST(1002, "异常积分规则不存在"),
    RISK_USER_RECORD_NOT_EXISTS(1003, "特殊名单用户不存在"),
    REPEATE_OPERATION_TO_CHANGE_BLACK_WHITE(1004, "当前用户已经是黑名单或白名单"),
    DOWNLOAD_TEMPLATE_FAILED(186, "文件模板下载失败"),
    USER_ALREADY_IN_BLACK_OR_WHITE(1005, ""),
    RISK_USER_AUDIT_HISTORY_NOT_EXIST(1006, "异常用户审核记录不存在"),
    RISK_USER_AUDIT_HISTORY_IS_PROCESSED(1007, "异常用户审核记录已经被处理"),
    RISH_CHECK_HANDLER_NOT_EXIST(108, "未检测到异常检测的实现类");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    MpBizCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
