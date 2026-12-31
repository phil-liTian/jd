package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class PutInCouponEntity {
    //
    // 摘要:
    //     投放ID【新增不填】【修改、删除必填】
    @JsonProperty("ID")
    private long id;
    //
    // 摘要:
    //     卡券模板ID【新增必填】【修改、删除不填】
    @JsonProperty("CardVoucherRuleID")
    private long cardVoucherRuleID;
    //
    // 摘要:
    //     卡券类型        None = 0,代金券 Vouchers = 1,折扣券 DiscountCoupon = 2,兑换券    ExchangeVoucher = 3,
    //     优惠券  Coupon = 4,   停车券   ParkingTicket = 5,   团购券   BuyCoupons = 6,   入场券   EntranceVoucher = 7
    @JsonProperty("Type")
    private Integer type;
    //
    // 摘要:
    //     投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券、10：积分换礼、11：问卷调查、 12：开放平台、13：兑换码、14：满赠、15：礼品卡促销、16：自动化营销、17：运动云勋章、18：邀请、19：生日礼、20：升级礼
    //     21：开卡、22：IMS主动、23：IMS自动实时、24：IMS自动定时、25：电商、26：青蛙券、27： 社群-圈子、28： IMS主动(集团) 29：IMS自动实时(集团)、30：
    //     IMS自动定时(集团)、31： 满赠(集团)、32：套餐大礼包、33：定制扫码积分、34：营销游戏、35：白得 36：领券中心、37：定制任务机制系统、38：天环广场试用商品券、39：天环广场试用奖励、40：勋章
    @JsonProperty("PutInChannelID")
    private long putInChannelID;
    //
    // 摘要:
    //     新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入
    @JsonProperty("StoreCount")
    private int storeCount;
    //
    // 摘要:
    //     每人最多领取数量（输入数字正整数）
    @JsonProperty("EPMaxGet")
    private int ePMaxGet;
    //
    // 摘要:
    //     是否开启每人无限领取
    @JsonProperty("IsEPMaxGetInfinite")
    private boolean isEPMaxGetInfinite;
    //
    // 摘要:
    //     每日最多领取数量（输入数字正整数）
    @JsonProperty("EDMaxGet")
    private int eDMaxGet;
    //
    // 摘要:
    //     是否开启每日无限领取
    @JsonProperty("IsEDMaxGetInfinite")
    private boolean isEDMaxGetInfinite;
    //
    // 摘要:
    //     每人每日最多领取数量（输入数字正整数）
    @JsonProperty("EPEDMaxGet")
    private int ePEDMaxGet;
    //
    // 摘要:
    //     是否开启每人每日无限领取
    @JsonProperty("IsEPEDMaxGetInfinite")
    private boolean isEPEDMaxGetInfinite;
    //
    // 摘要:
    //     第三方ID【各个子系统唯一ID】
    @JsonProperty("ThirdPartyID")
    private String thirdPartyID;
    //
    // 摘要:
    //     第三方名称
    @JsonProperty("ThirdPartyName")
    private String thirdPartyName;
    //
    // 摘要:
    //     第三方ID子项ID(比如优惠的奖励计划ID)
    @JsonProperty("ThirdPartyItemID")
    private String thirdPartyItemID;


    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getCardVoucherRuleID() {
        return cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public long getPutInChannelID() {
        return putInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getePMaxGet() {
        return ePMaxGet;
    }

    public void setePMaxGet(int ePMaxGet) {
        this.ePMaxGet = ePMaxGet;
    }

    public int geteDMaxGet() {
        return eDMaxGet;
    }

    public void seteDMaxGet(int eDMaxGet) {
        this.eDMaxGet = eDMaxGet;
    }

    public int getePEDMaxGet() {
        return ePEDMaxGet;
    }

    public void setePEDMaxGet(int ePEDMaxGet) {
        this.ePEDMaxGet = ePEDMaxGet;
    }

    public String getThirdPartyID() {
        return thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public String getThirdPartyItemID() {
        return thirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        this.thirdPartyItemID = thirdPartyItemID;
    }

    public boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean epMaxGetInfinite) {
        isEPMaxGetInfinite = epMaxGetInfinite;
    }


    public boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean edMaxGetInfinite) {
        isEDMaxGetInfinite = edMaxGetInfinite;
    }

    public boolean getIsEPEDMaxGetInfinite() {
        return isEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(boolean EPEDMaxGetInfinite) {
        isEPEDMaxGetInfinite = EPEDMaxGetInfinite;
    }


}
