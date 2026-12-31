package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 影院合作商类别
 */
public enum MovieCinemaPartnerType implements CommonEnum {
    
    NoPartner(0, "暂无合作商"),
    DingXin(1, "鼎新"),
    Gewara(2, "格瓦拉"),
    JinYi(3, "金逸"),
    Spider(4, "蜘蛛网");
    
    private final int code;
    private final String desc;
    
    MovieCinemaPartnerType(int code, String desc) {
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
