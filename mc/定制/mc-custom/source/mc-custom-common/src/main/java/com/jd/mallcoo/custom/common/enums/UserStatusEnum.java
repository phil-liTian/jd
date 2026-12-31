package com.jd.mallcoo.custom.common.enums;


/**
 * 用户状态
 */
public enum UserStatusEnum implements CommonEnum{

    /**
     * 正常
     */
    NORMAL(1, "正常"),

    /**
     * 冻结
     */
    FREEZE(2, "冻结");

    private final int code;
    private final String desc;

    UserStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        UserStatusEnum[] prints = UserStatusEnum.values();
        for (UserStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

    public static UserStatusEnum getEnum(int code) {
        UserStatusEnum[] o = UserStatusEnum.values();
        for (UserStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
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
