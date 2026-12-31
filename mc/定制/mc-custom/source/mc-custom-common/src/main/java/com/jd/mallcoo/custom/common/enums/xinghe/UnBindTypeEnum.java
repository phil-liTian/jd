package com.jd.mallcoo.custom.common.enums.xinghe;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
public enum UnBindTypeEnum implements CommonEnum {

    /**
     * 定制-后台解绑
     */
    CUSTOM_ADMIN(1, "定制-后台解绑"),
    /**
     * 定制-用户自行解绑
     */
    CUSTOM_USER(2, "用户自行解绑"),
    /**
     * 标准
     */
    STANDARD(3, "标准"),

    /**
     * 标准
     */
    OTHERS_CHANGE_UNBIND(4, "他人换绑");

    private final int code;
    private final String desc;

    UnBindTypeEnum(int code, String desc) {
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
