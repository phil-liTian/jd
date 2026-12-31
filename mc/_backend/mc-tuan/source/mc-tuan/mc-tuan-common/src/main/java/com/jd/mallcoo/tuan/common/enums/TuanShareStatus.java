package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购分账状态
 */
public enum TuanShareStatus implements CommonEnum {
    /**
     * 空
     */
    None(0, ""),

    /**
     * 待分账
     */
    Waiting(1, "待分账"),

    /**
     * 创建分账单失败
     */
    CreateFailed(2, "创建分账单失败"),

    /**
     * 分帐中
     */
    Sharing(3, "分帐中"),

    /**
     * 部分分账
     */
    PartialShared(4, "部分分账"),

    /**
     * 已分账
     */
    Success(5, "已分账"),

    /**
     * 无需分账
     */
    NotNeedShare(6, "无需分账");

    private final int code;
    private final String desc;

    TuanShareStatus(int code, String desc) {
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
