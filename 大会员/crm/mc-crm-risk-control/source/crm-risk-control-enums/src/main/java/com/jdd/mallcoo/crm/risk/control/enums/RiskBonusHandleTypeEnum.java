package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 异常积分处理方式
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
public enum RiskBonusHandleTypeEnum implements CommonEnum {

    NONE(0, "未知"),
    ZERO(1, "积零分"),
    REJECT(2, "驳回"),
    TO_AUDIT(3, "进入待审核列表"),
    AUDITED(4, "通过并生成审核记录"),
    BLACK_AUDITED(5, "黑名单进入待审核列表");

    private final int code;
    private final String desc;

    RiskBonusHandleTypeEnum(int code, String desc) {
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
