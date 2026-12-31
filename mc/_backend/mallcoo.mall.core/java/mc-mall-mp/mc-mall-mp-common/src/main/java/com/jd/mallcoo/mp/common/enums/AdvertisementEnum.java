package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 广告类型
 *
 * @author mallcoo
 */
public enum AdvertisementEnum implements CommonEnum {
    /**
     * 首页轮播
     */
    HOME_BANNER(1, "首页轮播"),
    /**
     * 弹窗广告
     */
    POPUP(2, "弹窗广告"),
    /**
     * 开屏广告
     */
    SPLASH(3, "开屏广告");

    private final int code;
    private final String desc;

    AdvertisementEnum(int code, String desc) {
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
