package com.jd.mallcoo.tuan.common.enums;

/**
 * 企微渠道
 */
public enum EnterpriseChannel implements CommonEnum {

    /**
     * 0-初始化 1-激活 2-未激活
     */
    None(0, "空"),
    /**
     * 微信
     */
    WeChat(1, "微信");

    private final int code;
    private final String desc;

    EnterpriseChannel(int code, String desc) {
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
