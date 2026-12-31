package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 移动端Js事件枚举
 *
 * @author mallcoo
 */
public enum MJsEventEnum implements CommonEnum {
    /**
     * 微信扫一扫
     */
    WX_SCAN(1, "微信扫一扫"),
    /**
     * 扫码积分
     */
    SCAN_INTEGRAL(101, "扫码积分"),
    /**
     * 拍照积分
     */
    PHOTO_INTEGRAL(102, "拍照积分");

    private final int code;
    private final String desc;

    MJsEventEnum(int code, String desc) {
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
