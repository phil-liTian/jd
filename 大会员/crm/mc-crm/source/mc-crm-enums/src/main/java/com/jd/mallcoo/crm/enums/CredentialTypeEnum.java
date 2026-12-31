package com.jd.mallcoo.crm.enums;

/**
 * 证件类型枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public enum CredentialTypeEnum {

    /**
     * 未配置
     */
    NONE(0, ""),
    /**
     * 身份证
     */
    ID_CARD(1, "身份证"),
    /**
     * 军官证
     */
    OFFICER(2, "军官证"),
    /**
     * 护照
     */
    PASSPORT(3, "护照"),
    /**
     * 港澳居民通行证
     */
    HANGKONG_AND_MACAO_RESIDENT_PASS(4, "港澳居民通行证"),
    /**
     * 台湾居民通行证
     */
    TAIWAN_RESIDENT_PASS(5, "台湾居民通行证"),
    /**
     * 其他
     */
    OTHER(6, "其他");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final CredentialTypeEnum[] VALUES = CredentialTypeEnum.values();

    CredentialTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static CredentialTypeEnum getEnum(int code) {
        for (CredentialTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
