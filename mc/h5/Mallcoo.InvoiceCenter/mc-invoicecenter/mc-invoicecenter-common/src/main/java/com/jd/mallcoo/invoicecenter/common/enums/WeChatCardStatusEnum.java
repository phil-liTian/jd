package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:39
 * @desc : 文件描述
 */
public enum WeChatCardStatusEnum implements CommonEnum{

    /**
     * 未知
     */
    UnKnow(-1, "--"),

    /**
     * 未授权
     */
    UnAuth(0, "未授权"),
    /**
     * 待插票
     */
    InsertingCard(1, "待插票"),
    /**
     * 已插票
     */
    InsertedCard(2, "已插票"),
    /**
     * 插票失败
     */
    InsertFail(-2, "插票失败");

    private final int code;
    private final String desc;

    WeChatCardStatusEnum(int code, String desc) {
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
