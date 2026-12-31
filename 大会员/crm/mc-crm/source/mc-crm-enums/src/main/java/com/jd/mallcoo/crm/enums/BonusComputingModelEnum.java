package com.jd.mallcoo.crm.enums;

public enum  BonusComputingModelEnum {

    /**
     * 四舍五入
     */
    Rounding (1),

    /**
     * 逢一进位
     */
    CarryOn (2),
    /**
     * 舍弃小数
     */
    LostSmallNum (3),

    /**
     *  保留小数
     */
    KeepSmallNum (4)
    ;
    private int code;

    BonusComputingModelEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }

    private static final BonusComputingModelEnum[] VALUES = BonusComputingModelEnum.values();

    public static BonusComputingModelEnum getEnum(int code) {
        for (BonusComputingModelEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }
        throw new IllegalArgumentException("枚举值错误");
    }
}
