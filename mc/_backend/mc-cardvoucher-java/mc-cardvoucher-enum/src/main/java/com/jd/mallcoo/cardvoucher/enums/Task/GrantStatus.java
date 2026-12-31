package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券冻结状态
 */
public enum GrantStatus implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 冻结中
     */
    FrozenIn(1, "冻结中"),

    /**
     * 解冻中
     */
    Thawing(2, "解冻中"),

    /**
     * 已解冻
     */
    Normal(3, "已解冻");

    private final int code;
    private final String desc;

    GrantStatus(int code, String desc) {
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
