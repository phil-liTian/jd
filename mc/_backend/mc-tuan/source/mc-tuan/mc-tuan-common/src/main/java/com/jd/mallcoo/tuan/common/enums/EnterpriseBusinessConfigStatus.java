package com.jd.mallcoo.tuan.common.enums;

public enum EnterpriseBusinessConfigStatus implements CommonEnum {
    /**
     * 0-初始化 1-激活 2-未激活
     */
    None(0, "空"),
    /**
     * 已激活
     */
    Actived(1, "已激活"),
    /**
     * 未激活
     */
    NotActive(2, "未激活");

    private final int code;
    private final String desc;

    EnterpriseBusinessConfigStatus(int code, String desc) {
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
