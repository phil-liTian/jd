package com.jd.mallcoo.crm.enums;

/**
 * 标准版积分规则层级
 *
 * @author gelian
 * @date 2020/9/8 20:13
 */
public enum BonusRuleLevelEnum {

    /**
     * 全局层|1（一般指本商场所有商户）
     */
    MALL(1),

    /**
     * 业态层|2
     */
    COMMERICIAL(2),

    /**
     * 商户层|3
     */
    SHOP(3),

    ;


    private int code;

    BonusRuleLevelEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }

    private static final BonusRuleLevelEnum[] VALUES = BonusRuleLevelEnum.values();

    public static BonusRuleLevelEnum getEnum(int code) {
        for (BonusRuleLevelEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
