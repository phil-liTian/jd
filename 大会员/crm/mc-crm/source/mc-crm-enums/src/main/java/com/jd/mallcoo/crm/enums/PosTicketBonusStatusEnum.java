package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 */
public enum PosTicketBonusStatusEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 待审核
     */
    WAIT_APPROVE(1, "待审核"),
    /**
     * 通过审核
     */
    APPROVED(2, "通过审核"),
    /**
     * 驳回
     */
    REJECT(3, "驳回");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final PosTicketBonusStatusEnum[] VALUES = PosTicketBonusStatusEnum.values();

    PosTicketBonusStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static PosTicketBonusStatusEnum getEnum(int code) {
        for (PosTicketBonusStatusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
