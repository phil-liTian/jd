package com.jd.mallcoo.open.contract.proxy.dto.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 卡券投放Entity
 */
public class PutInCouponEntity {
    /**
     * 投放ID【新增不填】【修改、删除必填】
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 卡券模板ID【新增必填】【修改、删除不填】
     */
    @JsonProperty("CardVoucherRuleID")
    private Long cardVoucherRuleID;

    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券、10：积分换礼、11：问卷调查、 12：开放平台、13：兑换码、14：满赠、15：礼品卡促销、16：自动化营销、17：运动云勋章、18：邀请、19：生日礼、20：升级礼
     * 21：开卡、22：IMS主动、23：IMS自动实时、24：IMS自动定时、25：电商、26：青蛙券、27： 社群、28： IMS主动(集团) 29：IMS自动实时(集团)、30：
     * IMS自动定时(集团)、31： 满赠(集团)、32：套餐大礼包、33：定制扫码积分、34：营销游戏、35：白得 36：领券中心、37：定制任务机制系统、38：天环广场试用商品券、39：天环广场试用奖励、40：勋章、41：IFS定制消费积分换券、42：前滩太古里-智能跑道
     * 43：IFS定制Office Club会员发券、44：券码添加、45：领取码添加、46：定制积分换礼活动、47：荟聚服务-物品领取、 48：荟聚服务-礼品包装、49：渝北吾悦-到店打卡、50：吾悦-商户券营销、51：渝北吾悦-预约抽签、53：尚嘉中心-消费返现、54：成都天府大悦城-定制新人礼
     */
    @JsonProperty("PutInChannelID")
    private Long putInChannelID;

    /**
     * 新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入
     */
    @JsonProperty("StoreCount")
    private int storeCount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    private int epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    private boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    private int edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    private boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPEDMaxGet")
    private int epedMaxGet;

    /**
     * 是否开启每人每日无限领取
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 第三方ID【各个子系统唯一ID】
     */
    @JsonProperty("ThirdPartyID")
    private Object thirdPartyID;

    /**
     * 第三方名称
     */
    @JsonProperty("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    @JsonProperty("ThirdPartyItemID")
    private Object thirdPartyItemID;

    public PutInCouponEntity() {
    }

    public PutInCouponEntity(Long id, Object thirdPartyID) {
        this.id = id;
        this.thirdPartyID = thirdPartyID;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCardVoucherRuleID() {
        return cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(Long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getPutInChannelID() {
        return putInChannelID;
    }

    public void setPutInChannelID(Long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getEpMaxGet() {
        return epMaxGet;
    }

    public void setEpMaxGet(int epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) {
        this.isEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public int getEdMaxGet() {
        return edMaxGet;
    }

    public void setEdMaxGet(int edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) {
        this.isEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public int getEpedMaxGet() {
        return epedMaxGet;
    }

    public void setEpedMaxGet(int epedMaxGet) {
        this.epedMaxGet = epedMaxGet;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return isEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean isEPEDMaxGetInfinite) {
        this.isEPEDMaxGetInfinite = isEPEDMaxGetInfinite;
    }

    public Object getThirdPartyID() {
        return thirdPartyID;
    }

    public void setThirdPartyID(Object thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public Object getThirdPartyItemID() {
        return thirdPartyItemID;
    }

    public void setThirdPartyItemID(Object thirdPartyItemID) {
        this.thirdPartyItemID = thirdPartyItemID;
    }
}
