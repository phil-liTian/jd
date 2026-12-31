package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券变更渠道(渠道代表业务类型)
 */
public enum CouponChangeChannel implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    
    /**
     * 猫管家
     */
    MallManager(1, "猫管家"),
    
    /**
     * 后台
     */
    MP(2, "后台"),
    
    /**
     * 口令核销
     */
    PassWord(3, "口令核销"),
    
    /**
     * 系统
     */
    System(4, "系统"),
    
    /**
     * 停车
     */
    Parking(5, "停车"),
    
    /**
     * 开放平台
     */
    OpenPlatform(6, "开放平台"),
    
    /**
     * C端用户-轻应用
     */
    Client_Lapp(7, "C端用户-轻应用"),
    
    /**
     * C端用户-微信
     */
    Client_WX(8, "C端用户-微信"),
    
    /**
     * 会员系统
     */
    UserSystem(9, "会员系统"),
    
    /**
     * 团购
     */
    Groupbuy(10, "团购"),
    
    /**
     * C端用户-苹果
     */
    Client_IOS(11, "C端用户-苹果");
    
    private final int code;
    private final String desc;
    
    CouponChangeChannel(int code, String desc) {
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
