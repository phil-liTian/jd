package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

public class CheckVCodeParam {
    //
    // 摘要:
    //     VCode
    public String VCode;

    //
    // 摘要:
    //     商场ID
    public long MallID;

    //
    // 摘要:
    //     商户ID
    public long ShopID;

    //
    // 摘要:
    //     核销来源（如果传入，则会做“券适用业务渠道检查”，请所有调用此接口的业务都加上）
    public Integer ChangeChannel;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public Integer getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(Integer changeChannel) {
        ChangeChannel = changeChannel;
    }
}
