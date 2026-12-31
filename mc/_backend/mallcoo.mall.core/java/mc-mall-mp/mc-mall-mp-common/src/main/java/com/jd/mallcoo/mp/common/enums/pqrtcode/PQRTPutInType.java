package com.jd.mallcoo.mp.common.enums.pqrtcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 投放点类型
 */
public enum PQRTPutInType implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    Shop(1, "商户"),
    Mall(2, "商场"),
    Other(3, "其他");
    
    private final int code;
    private final String desc;
    
    PQRTPutInType(int code, String desc) {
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
