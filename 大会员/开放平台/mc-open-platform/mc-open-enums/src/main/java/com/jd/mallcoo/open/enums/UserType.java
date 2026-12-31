package com.jd.mallcoo.open.enums;

public enum UserType {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 标准版后台
     */
    SP_MP(1, "标准版后台"),

    /**
     * 标准版Lapp
     */
    SP_Lapp(2, "标准版Lapp");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;


    UserType(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static UserType getEnum(int code) {
        for (UserType e : UserType.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        return null;
    }

}
