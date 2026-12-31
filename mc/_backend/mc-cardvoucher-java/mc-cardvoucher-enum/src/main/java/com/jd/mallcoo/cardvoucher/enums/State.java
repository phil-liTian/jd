package com.jd.mallcoo.cardvoucher.enums;

/**
 * 状态
 */
public enum State implements com.jd.mallcoo.cardvoucher.enums.CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 删除
     */
    Deleted(1, "删除"),

    /**
     * 冻结
     */
    Freezed(2, "冻结"),

    /**
     * 正常
     */
    Normal(3, "正常");

    private final int code;
    private final String desc;

    State(int code, String desc) {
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
