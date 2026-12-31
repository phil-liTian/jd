package com.jd.mallcoo.common.apidto.hangfire.request;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * @author yuanchengman
 * @date 2022-05-30
 */
public enum StagingRequestMode implements CommonEnum {
    /**
     * Nil
     */
    Nil(0, ""),
    /**
     * MultiMall
     */
    MultiMall(1, "");

    private final int code;
    private final String desc;

    StagingRequestMode(int code, String desc) {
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
