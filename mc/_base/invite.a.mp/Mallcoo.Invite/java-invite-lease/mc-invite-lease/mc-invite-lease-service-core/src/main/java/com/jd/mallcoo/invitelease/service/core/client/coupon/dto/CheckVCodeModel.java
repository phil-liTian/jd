package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

public class CheckVCodeModel {
    //
    // 摘要:
    //     券名称(标题)
    public String Name;

    //
    // 摘要:
    //     卡券模板ID
    public long CardVoucherRuleID;

    //
    // 摘要:
    //     副标题
    public String Subtitle;

    //
    // 摘要:
    //     简介
    public String Desc;

    //
    // 摘要:
    //     核销方（1:不用核销 2：商场 3：商家）
    public int Verification;

    //
    // 摘要:
    //     使用时段
    public String UsePartTime;

    //
    // 摘要:
    //     客服电话
    public String ConsumerHotline;

    //
    // 摘要:
    //     使用须知
    public String UseDesc;

    //
    // 摘要:
    //     可被使用的券信息
//    public List<CouponInfo_CheckVCode> CouponInfos;

    //
    // 摘要:
    //     可使用店铺集合
//    public List<ShopInfo_CheckVCode> ShopInfo;


    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String subtitle) {
        Subtitle = subtitle;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public String getUsePartTime() {
        return UsePartTime;
    }

    public void setUsePartTime(String usePartTime) {
        UsePartTime = usePartTime;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        ConsumerHotline = consumerHotline;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String useDesc) {
        UseDesc = useDesc;
    }
}
