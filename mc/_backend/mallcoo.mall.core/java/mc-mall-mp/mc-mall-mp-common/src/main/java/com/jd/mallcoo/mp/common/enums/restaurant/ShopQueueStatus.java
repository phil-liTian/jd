package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * ShopQueueStatus
 */
public enum ShopQueueStatus implements CommonEnum {
    Normal(0, "正常可领号"),
    OffLineQueue(1, "线下取号"),
    NoQueue(2, "不用排队"),
    ShopRest(3, "商户休息中"),
    StopQueue(4, "暂停取号"),
    OffLine(5, "没联网");
    
    private final int code;
    private final String desc;
    
    ShopQueueStatus(int code, String desc) {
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
