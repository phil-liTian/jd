package com.jd.mallcoo.sms.center.common.enums.setting;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 * 第三方推送方式
 */
public enum ThirdPushMethodEnum implements CommonEnum {
    /**
     * 第三方推送推送
     */
    PUSH(1, "推送"),
    /**
     * 主动拉取
     */
    PULL(2, "拉取");
    private final int code;
    private final String desc;

    ThirdPushMethodEnum(int code, String desc) {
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
