package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 脱敏类型
 *
 * @author yuanchengman
 * @date 2021-01-26
 */
public enum SensitiveTypeEnum implements CommonEnum {
    /**
     * 不脱敏
     */
    NONE(0, "None"),
    /**
     * 中文姓名
     */
    CHINESE_NAME(1, "Name"),
    /**
     * 身份证号
     */
    ID_CARD(2, "IdCardNumber"),
    /**
     * 座机号
     */
    FIXED_PHONE(3, "FixMobile"),
    /**
     * 手机号
     */
    MOBILE_PHONE(4, "Mobile"),
    /**
     * 地址
     */
    ADDRESS(5, "HomeAddress"),
    /**
     * 邮箱
     */
    EMAIL(6, "Email"),
    /**
     * 银行卡号
     */
    BANK_CARD(7, "BankCard"),
    /**
     * 密码
     */
    PASSWORD(8, "Password"),
    /**
     * 车牌号
     */
    CAR_NUMBER(9, "CarNumber");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    SensitiveTypeEnum(int code, String desc) {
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

    private static final SensitiveTypeEnum[] VALUES = SensitiveTypeEnum.values();

    public static SensitiveTypeEnum getEnum(int code) {
        for (SensitiveTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
