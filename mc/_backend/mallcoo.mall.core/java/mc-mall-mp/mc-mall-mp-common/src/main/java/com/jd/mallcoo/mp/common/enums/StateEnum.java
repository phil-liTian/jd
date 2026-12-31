package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 状态枚举
 *
 * @author mallcoo
 */
public enum StateEnum implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    NONE(0, "无意义的，防止某些序列化工具在序列化时报错"),
    /**
     * 删除
     */
    DELETED(-1, "删除"),
    /**
     * 冻结
     */
    FREEZED(0, "冻结"),
    /**
     * 正常
     */
    NORMAL(1, "正常");

    private final int code;
    private final String desc;

    StateEnum(int code, String desc) {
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
