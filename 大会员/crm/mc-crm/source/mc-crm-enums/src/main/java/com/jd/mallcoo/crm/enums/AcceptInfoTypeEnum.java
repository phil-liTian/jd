package com.jd.mallcoo.crm.enums;

/**
 * 接受信息方式
 *
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
public enum AcceptInfoTypeEnum implements CommonEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 邮件
     */
    EMAIL(1, "邮件"),
    /**
     * 邮递
     */
    POST(2, "邮递"),
    /**
     * 短信
     */
    MESSAGE(3, "短信"),
    /**
     * 微信
     */
    WECHAT(4, "微信");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final AcceptInfoTypeEnum[] VALUES = AcceptInfoTypeEnum.values();

    AcceptInfoTypeEnum(int code, String desc) {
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

    public static AcceptInfoTypeEnum getEnum(int code) {
        for (AcceptInfoTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
