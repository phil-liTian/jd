package com.jd.mallcoo.track.message.mq.enums;

import com.fasterxml.jackson.annotation.JsonValue;
import com.jd.mallcoo.track.common.enumConverter.BaseEnum;

/**
 * 埋点标识类型枚举，定义埋点的标识类型。
 * <p>包括静态标识和动态标识两种类型。</p>
 */
public enum TrackMarkType implements BaseEnum {

    /**
     * 未定义
     */
    undefined(1, "静态标识"),

    /**
     * 静态标识
     */
    Static(1, "静态标识"),

    /**
     * 动态标识
     */
    Dynamic(2, "动态标识");

    /**
     * 类型编码
     */
    private final int code;

    /**
     * 类型描述
     */
    private final String desc;

    /**
     * 构造函数
     *
     * @param code 类型编码
     * @param desc 类型描述
     */
    TrackMarkType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    /**
     * 获取 JSON 序列化值
     *
     * @return 类型编码
     */
    @JsonValue
    public Integer getValue() {
        return this.code;
    }

    /**
     * 获取类型编码
     *
     * @return 类型编码
     */
    @Override
    public Integer getCode() {
        return this.code;
    }

    /**
     * 获取类型名称
     *
     * @return 枚举名称
     */
    @Override
    public String getName() {
        return this.name();
    }
}
