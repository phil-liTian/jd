package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 用户行为
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
public enum UserActionEnum implements CommonEnum {

    NONE(0, "未知"),
    REGISTER(1, "开卡"),
    CONSUME(2, "消费积分"),
    BONUS_OTHER(3, "增加积分（其他）"),
    BONUS_USE(4, "使用积分"),
    TO_AUDIT(5, "积分需要审核");

    private final int code;
    private final String desc;

    UserActionEnum(int code, String desc) {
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
