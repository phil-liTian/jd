package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券激活状态枚举
 */
public enum ActiveStatus implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 草稿 | 1
     */
    Draft(1, "草稿"),

    /**
     * 已激活 | 2
     */
    Activated(2, "已激活"),

    /**
     * 已停用 | 3
     */
    Disabled(3, "已停用"),

    /**
     * 已驳回 | 4
     */
    Reject(4, "已驳回");

    private final int code;
    private final String desc;

    ActiveStatus(int code, String desc) {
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
