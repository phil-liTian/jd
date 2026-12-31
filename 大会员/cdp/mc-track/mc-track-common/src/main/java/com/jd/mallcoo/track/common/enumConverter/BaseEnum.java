package com.jd.mallcoo.track.common.enumConverter;

/**
 * 枚举基础接口，定义枚举类的通用方法。
 * <p>所有需要自动转换的枚举类都需要实现此接口。</p>
 */
public interface BaseEnum {

    /**
     * 获取枚举编码
     *
     * @return 枚举编码
     */
    Integer getCode();

    /**
     * 获取枚举名称
     *
     * @return 枚举名称
     */
    String getName();
}