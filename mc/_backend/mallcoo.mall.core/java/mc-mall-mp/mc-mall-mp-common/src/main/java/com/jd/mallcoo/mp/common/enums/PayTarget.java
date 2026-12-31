package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 支付对象(电影|1,会员卡|2,团购|3,特卖|4,停车费|5,7|预付卡,1000|电商平台MMall)
 */
public enum PayTarget implements CommonEnum {
    Cinema(1, "电影"),
    CinemaCard(2, "会员卡"),
    Groupon(3, "团购"),
    Product(4, "特卖"),
    ParkFee(5, "停车费"),
    PrepaidCard(7, "预付卡"),
    AuctionMoney(8, "拍卖押金"),
    AuctionOrder(9, "拍卖尾款"),
    MMall(1000, "电商平台支付"),
    Web(2000, "纯静态页面的分享");
    
    private final int code;
    private final String desc;
    
    PayTarget(int code, String desc) {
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