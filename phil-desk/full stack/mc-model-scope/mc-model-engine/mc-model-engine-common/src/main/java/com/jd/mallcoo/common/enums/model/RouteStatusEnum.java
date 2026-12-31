package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 路由模板状态枚举
 *
 * @author mallcoo
 */
public enum RouteStatusEnum implements CommonEnum {
    DRAFT(0, "草稿"),
    ONLINE(1, "上线"),
    OFFLINE(2, "停用");

    private final Integer code;
    private final String desc;

    RouteStatusEnum(Integer code, String desc) {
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
