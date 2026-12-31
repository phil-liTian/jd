package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 系统功能类型枚举
 *
 * @author mallcoo
 */
public enum SysfuncOptionTypeEnum implements CommonEnum {
    /**
     * 自定义链接
     */
    CUSTOM_URL(0, "自定义链接"),
    /**
     * 标签
     */
    LABEL(1, "标签"),
    /**
     * url，包括C端列表及其他页面
     */
    URL(2, "url"),
    /**
     * js事件，如微信扫一扫、拍照等
     */
    JS_EVENT(3, "js事件"),
    /**
     * 一级分类
     */
    CATEGORY(4, "一级分类"),
    /**
     * 二级分类
     */
    SUB_CATEGORY(5, "二级分类"),
    /**
     * 详情（表示列表中某一个详情）
     */
    DETAIL(6, "详情");

    private final int code;
    private final String desc;

    SysfuncOptionTypeEnum(int code, String desc) {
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
