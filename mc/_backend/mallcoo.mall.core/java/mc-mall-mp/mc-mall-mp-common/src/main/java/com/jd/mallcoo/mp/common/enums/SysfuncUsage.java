package com.jd.mallcoo.mp.common.enums;

/**
 * 系统功能资源用途枚举
 * 如首页滚屏、首页菜单、侧边栏等
 *
 * @author mallcoo
 */
public enum SysfuncUsage implements CommonEnum {
    /**
     * 首页导航
     */
    INDEX_NAVIGATOR(1, "首页导航"),
    /**
     * 首页轮播
     */
    FOCUS_PHOTO(2, "首页轮播"),
    /**
     * 首页菜单
     */
    INDEX_MENU(3, "首页菜单"),
    /**
     * 通用行组件
     */
    ROW(8, "通用行组件"),
    /**
     * 个人中心
     */
    USER_CENTER(9, "个人中心"),
    /**
     * 微信底部菜单
     */
    WEIXIN_MENU(11, "微信底部菜单"),
    /**
     * APP闪屏广告
     */
    APP_ADVERTISEMENT(21, "APP闪屏广告");

    private final int code;
    private final String desc;

    SysfuncUsage(int code, String desc) {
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
