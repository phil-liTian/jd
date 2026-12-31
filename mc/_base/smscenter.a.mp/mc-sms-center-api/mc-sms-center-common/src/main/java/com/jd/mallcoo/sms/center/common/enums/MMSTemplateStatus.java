package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author liuxiaoqing45
 * @date 2024-01-17
 */
public enum MMSTemplateStatus implements CommonEnum {
    /**
     * 审核驳回
     */
    AUDIT_REJECT(-3,"审核驳回"),
    /**
     * 失效
     */
    INVALID (-2,"失效"),
    /// <SUMMARY>
    /// 审核失败
    /// </SUMMARY>
    AUDIT_FAIL (-1,"审核失败"),
    /// <SUMMARY>
    /// 未知的状态
    /// </SUMMARY>
    NONE (0,"未知的状态"),
    /// <SUMMARY>
    /// 待审核
    /// </SUMMARY>
    PENDING_REVIEW (1,"待审核"),
    /// <SUMMARY>
    /// 审核成功
    /// </SUMMARY>
    AUDIT_SUCCESS (2,"审核成功");

    private final int code;
    private final String desc;

    MMSTemplateStatus(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
