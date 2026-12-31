package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 核销来源(废弃)
 * @deprecated 废弃，换成了 Mc.CardVoucher.Enum.CouponChangeChannelV2
 */
@Deprecated
public enum VerificationSource implements CommonEnum {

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
    Backend(2, "后台"),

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
     * 团购
     */
    Groupbuy(7, "团购"),

    /**
     * 会员系统
     */
    UserSystem(8, "会员系统");

    private final int code;
    private final String desc;

    VerificationSource(int code, String desc) {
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
