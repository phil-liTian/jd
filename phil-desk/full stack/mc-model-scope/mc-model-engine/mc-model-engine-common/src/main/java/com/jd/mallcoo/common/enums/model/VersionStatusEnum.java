package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 版本状态枚举
 *
 * @author mallcoo
 */
public enum VersionStatusEnum implements CommonEnum {
    DRAFT(0, "草稿"),
    ONLINE(1, "上线"),
    OFFLINE(2, "停用");

    private final Integer code;
    private final String desc;

    VersionStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
