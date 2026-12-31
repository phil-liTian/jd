package com.jd.mallcoo.custom.common.enums.xinghe;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-01-15
 */
public enum BindSourceEnum implements CommonEnum {
    /**
     * 初始化数据
     */
    INIT(1,"用户自行绑定"),

    /**
     * 标准绑定
     */
    STANDARD_BIND(2,"用户自行绑定"),

    /**
     * 定制-用户
     */
    CUSTOM_USER(3,"用户自行绑定"),

    /**
     * 标准解绑
     */
    STANDARD_UNBIND(4,"用户自行绑定"),
    /**
     * 定制-后台
     */
    CUSTOM_ADMIN(5,"后端绑定");

    private final int code;
    private final String desc;

    BindSourceEnum(int code, String desc) {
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
