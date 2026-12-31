package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户排序
 */
public enum ShopSort implements CommonEnum {
    
    Default(1, "默认排序"),
    LaudMost(2, "点赞最多"),
    DiscountFirst(3, "优惠优先"),
    GrouponFirst(4, "团购优先"),
    ActivityFirst(5, "活动优先"),
    PinYinAscending(6, "名称A~Z"),
    PinYinDescending(7, "名称Z~A");
    
    private final int code;
    private final String desc;
    
    ShopSort(int code, String desc) {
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
