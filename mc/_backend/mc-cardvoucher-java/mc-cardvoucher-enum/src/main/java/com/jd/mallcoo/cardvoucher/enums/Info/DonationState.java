package com.jd.mallcoo.cardvoucher.enums.Info;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 转赠状态
 */
public enum DonationState implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),
    
    /**
     * 待领取
     */
    UnReceive(1, "待领取"),
    
    /**
     * 已领取
     */
    Receive(2, "已领取");
    
    private final int code;
    private final String desc;
    
    DonationState(int code, String desc) {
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
