package com.jd.mallcoo.mp.common.enums.pqrcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 带参二维码业务类型
 */
public enum PQRBusinessType implements CommonEnum {
    Park(1, "停车场"),
    Wifi(2, "场内WiFi"),
    Poster(3, "场内海报"),
    Shop(4, "商户店铺"),
    Other(5, "其他"),
    GroundStaff(6, "地推人员");
    
    private final int code;
    private final String desc;
    
    PQRBusinessType(int code, String desc) {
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
