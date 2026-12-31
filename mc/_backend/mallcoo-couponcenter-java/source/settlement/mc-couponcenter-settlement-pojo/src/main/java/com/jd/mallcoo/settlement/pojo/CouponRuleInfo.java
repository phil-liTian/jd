package com.jd.mallcoo.settlement.pojo;

import com.jd.mallcoo.pojo.entity.JoinShop;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class CouponRuleInfo {
    /**
     * 主键ID
     */
    @Id
    private long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    // 券投放
    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 投放ID（PutInCouponManage.ID）
     */
    @Field("PICMID")
    private long picmid;

    /**
     * 投放渠道ID
     */
    @Field("PICID")
    private long picid;

    /**
     * 一级渠道ID(活动ID）
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 一级渠道名称（活动名称）
     */
    @Field("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 券投放创建时间
     */
    @Field("PICMCreateTime")
    private LocalDateTime picmCreateTime;

    // 券模板
    /**
     * 卡券规则模板ID
     */
    @Field("RuleID")
    private long ruleID;

    /**
     * 卡券规则模板编号
     */
    @Field("RuleNo")
    private String ruleNo;

    /**
     * 卡券类型（CardVoucherType枚举）
     */
    @Field("Type")
    private int type;

    /**
     * 券名称
     */
    @Field("Name")
    private String name;

    // 有效期
    /**
     * 有效期类别（IndateType枚举）
     */
    @Field("IndateType")
    private int indateType;

    // 固定日期【IndateType.Fixed】
    /**
     * 固定日期[开始]
     */
    @Field("FixedDateBegin")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @Field("FixedDateEnd")
    private LocalDateTime fixedDateEnd;

    // 相对有效期【多少天】【IndateType.RelativeDays】
    /**
     * 延后生效天数
     */
    @Field("DelayEffectiveDays")
    private int delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @Field("DelayEffectiveTime")
    private LocalDateTime delayEffectiveTime;

    /**
     * 有效天数
     */
    @Field("EffectiveDays")
    private int effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @Field("EffectiveTime")
    private LocalDateTime effectiveTime;

    // 相对有效期【年、月、周】【IndateType.RelativeCycle】
    /**
     * 相对有效期周期类别（DateCycleType枚举）
     */
    @Field("DateCycleType")
    private int dateCycleType;

    /**
     * 减免金额【代金券专用】
     */
    @Field("ReduceMoney")
    private Double reduceMoney;

    // 券适用业务
    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @Field("IsAllApplyBusiness")
    private boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合（CouponChangeChannelV2枚举）
     */
    @Field("ApplyChannelList")
    private List<Integer> applyChannelList;

    /**
     * 是否需结算
     */
    @Field("InSettlement")
    private Boolean inSettlement;

    /**
     * 抖音券ID
     */
    @Field("DyCouponID")
    private String dyCouponID;

    /**
     * 参与商家集合（核销商户）
     */
    @Field("JoinShopList")
    private List<JoinShop> joinShopList;

    /**
     * 券模板创建时间
     */
    @Field("RuleCreateTime")
    private LocalDateTime ruleCreateTime;

    /**
     * 券模板最后修改时间
     */
    @Field("RuleUpdateTime")
    private LocalDateTime ruleUpdateTime;

    // Tuanoffer/GiftInfo
    /**
     * 活动开始时间
     */
    @Field("ABeginTime")
    private LocalDateTime aBeginTime;

    /**
     * 活动结束时间
     */
    @Field("AEndTime")
    private LocalDateTime aEndTime;

    /**
     * 活动价
     */
    @Field("APrice")
    private double aPrice;

    /**
     * 活动创建人
     */
    @Field("ACreateName")
    private String aCreateName;

    /**
     * 活动创建时间
     */
    @Field("ACreateTime")
    private LocalDateTime aCreateTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getPicmid() {
        return picmid;
    }

    public void setPicmid(long picmid) {
        this.picmid = picmid;
    }

    public long getPicid() {
        return picid;
    }

    public void setPicid(long picid) {
        this.picid = picid;
    }

    public String getThirdPartyID() {
        return this.thirdPartyID;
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

    public LocalDateTime getPicmCreateTime() {
        return picmCreateTime;
    }

    public void setPicmCreateTime(LocalDateTime picmCreateTime) {
        this.picmCreateTime = picmCreateTime;
    }

    public long getRuleID() {
        return this.ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getIndateType() {
        return indateType;
    }

    public void setIndateType(int indateType) {
        this.indateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return fixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.fixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return fixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.fixedDateEnd = fixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return delayEffectiveDays;
    }

    public void setDelayEffectiveDays(int delayEffectiveDays) {
        this.delayEffectiveDays = delayEffectiveDays;
    }

    public LocalDateTime getDelayEffectiveTime() {
        return delayEffectiveTime;
    }

    public void setDelayEffectiveTime(LocalDateTime delayEffectiveTime) {
        this.delayEffectiveTime = delayEffectiveTime;
    }

    public int getEffectiveDays() {
        return effectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        this.effectiveDays = effectiveDays;
    }

    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public int getDateCycleType() {
        return dateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        this.dateCycleType = dateCycleType;
    }

    public Double getReduceMoney() {
        return reduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.reduceMoney = reduceMoney;
    }

    public boolean getIsAllApplyBusiness() {
        return isAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean isAllApplyBusiness) {
        this.isAllApplyBusiness = isAllApplyBusiness;
    }

    public List<Integer> getApplyChannelList() {
        return applyChannelList;
    }

    public void setApplyChannelList(List<Integer> applyChannelList) {
        this.applyChannelList = applyChannelList;
    }

    public Boolean getInSettlement() {
        return inSettlement;
    }

    public void setInSettlement(Boolean inSettlement) {
        this.inSettlement = inSettlement;
    }

    public String getDyCouponID() {
        return this.dyCouponID;
    }

    public void setDyCouponID(String dyCouponID) {
        this.dyCouponID = dyCouponID;
    }

    public List<JoinShop> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<JoinShop> joinShopList) {
        this.joinShopList = joinShopList;
    }

    public LocalDateTime getRuleCreateTime() {
        return ruleCreateTime;
    }

    public void setRuleCreateTime(LocalDateTime ruleCreateTime) {
        this.ruleCreateTime = ruleCreateTime;
    }

    public LocalDateTime getRuleUpdateTime() {
        return ruleUpdateTime;
    }

    public void setRuleUpdateTime(LocalDateTime ruleUpdateTime) {
        this.ruleUpdateTime = ruleUpdateTime;
    }

    public LocalDateTime getaBeginTime() {
        return aBeginTime;
    }

    public void setaBeginTime(LocalDateTime aBeginTime) {
        this.aBeginTime = aBeginTime;
    }

    public LocalDateTime getaEndTime() {
        return aEndTime;
    }

    public void setaEndTime(LocalDateTime aEndTime) {
        this.aEndTime = aEndTime;
    }

    public double getaPrice() {
        return aPrice;
    }

    public void setaPrice(double aPrice) {
        this.aPrice = aPrice;
    }

    public String getaCreateName() {
        return aCreateName;
    }

    public void setaCreateName(String aCreateName) {
        this.aCreateName = aCreateName;
    }

    public LocalDateTime getaCreateTime() {
        return aCreateTime;
    }

    public void setaCreateTime(LocalDateTime aCreateTime) {
        this.aCreateTime = aCreateTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
