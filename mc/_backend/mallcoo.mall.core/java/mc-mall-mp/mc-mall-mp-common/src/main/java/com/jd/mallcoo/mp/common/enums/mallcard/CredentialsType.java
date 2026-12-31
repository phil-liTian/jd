package com.jd.mallcoo.mp.common.enums.mallcard;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 证件类型
 */
public enum CredentialsType implements CommonEnum {
    IDCard(1, "身份证"),
    Officer(2, "军官证"),
    Passport(3, "护照"),
    HangkongAndMacaoResidentPass(4, "港澳居民通行证"),
    TaiwanResidentPass(5, "台湾居民通行证"),
    Other(6, "其他");
    
    private final int code;
    private final String desc;
    
    CredentialsType(int code, String desc) {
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
