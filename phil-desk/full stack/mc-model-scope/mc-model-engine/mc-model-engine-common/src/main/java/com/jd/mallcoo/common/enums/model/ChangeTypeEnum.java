package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 变更日志操作类型枚举
 *
 * @author mallcoo
 */
public enum ChangeTypeEnum implements CommonEnum {
    CREATE(1, "新增"),
    UPDATE(2, "更新"),
    ONLINE(3, "上线"),
    OFFLINE(4, "停用"),
    DELETE(5, "删除"),
    SUBSCRIBE(6, "订阅"),
    UNSUBSCRIBE(7, "取消订阅");

    private final Integer code;
    private final String desc;

    ChangeTypeEnum(Integer code, String desc) {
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
