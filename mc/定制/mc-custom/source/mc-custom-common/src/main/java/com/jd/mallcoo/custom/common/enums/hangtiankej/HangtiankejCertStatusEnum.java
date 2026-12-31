package com.jd.mallcoo.custom.common.enums.hangtiankej;

/**
 * 认证状态枚举
 * @author JoyCode
 * @date 2025-03-06
 */
public enum HangtiankejCertStatusEnum {

    /**
     * 待认证/未认证
     */
    NOT_CERTIFIED(-1, "待认证"),

    /**
     * 待审核
     */
    PENDING(0, "待审核"),

    /**
     * 认证中
     */
    IN_PROGRESS(1, "认证中"),

    /**
     * 已通过/认证成功
     */
    APPROVED(2, "已通过"),

    /**
     * 未通过/认证失败
     */
    REJECTED(3, "未通过");

    private final Integer code;
    private final String desc;

    HangtiankejCertStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public Integer getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    /**
     * 根据code获取枚举
     */
    public static HangtiankejCertStatusEnum getByCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (HangtiankejCertStatusEnum statusEnum : values()) {
            if (statusEnum.getCode().equals(code)) {
                return statusEnum;
            }
        }
        return null;
    }
}