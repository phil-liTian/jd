package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 星座
 */
public enum Constellation implements CommonEnum {
    
    Ari(0, "白羊"),
    Tau(1, "金牛"),
    Gem(2, "双子"),
    Can(3, "巨蟹"),
    Leo(4, "狮子"),
    Vir(5, "处女"),
    Lib(6, "天秤"),
    Sco(7, "天蝎"),
    Sag(8, "射手"),
    Cap(9, "摩羯"),
    Aqu(10, "水瓶"),
    Pis(11, "双鱼");
    
    private final int code;
    private final String desc;
    
    Constellation(int code, String desc) {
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
