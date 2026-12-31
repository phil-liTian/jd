package com.jd.mallcoo.mp.common.enums.app;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * AdvertisementType
 */
public enum AdvertisementType implements CommonEnum {
    LoadPageAdvertisement(1, "加载页广告");
    
    private final int code;
    private final String desc;
    
    AdvertisementType(int code, String desc) {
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
