package com.jd.mallcoo.cardvoucher.enums.Custom;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 币种
 */
public enum PayCurrenType implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),
    
    /**
     * 人名币
     */
    RMB(1, "人名币"),
    
    /**
     * 港币
     */
    HKD(2, "港币");
    
    private final int code;
    private final String desc;
    
    PayCurrenType(int code, String desc) {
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
