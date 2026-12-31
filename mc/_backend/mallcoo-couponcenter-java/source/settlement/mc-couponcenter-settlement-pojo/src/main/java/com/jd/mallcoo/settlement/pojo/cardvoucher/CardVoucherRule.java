package com.jd.mallcoo.settlement.pojo.cardvoucher;

import com.jd.mallcoo.pojo.entity.JoinShop;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 卡券模板信息实体
 */
public class CardVoucherRule {

    /**
     * 卡券模板ID
     */
    @Id
    private long id;

    /**
     * 卡券模板编号
     */
    @Field("RuleNo")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @Field("Name")
    private String name;

    /**
     * 卡券类型
     * 枚举类型：CardVoucherType
     */
    @Field("Type")
    private int type;

    /**
     * 减免金额【代金券专用】
     */
    @Field("ReduceMoney")
    private Double reduceMoney;

    /**
     * 有效期类别
     * 枚举类型：IndateType
     */
    @Field("IndateType")
    private int indateType;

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

    /**
     * 延后生效天数
     */
    @Field("DelayEffectiveDays")
    private int delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @Field("DelayEffectiveTime")
    private String delayEffectiveTime;

    /**
     * 有效天数
     */
    @Field("EffectiveDays")
    private int effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @Field("EffectiveTime")
    private String effectiveTime;

    /**
     * 相对有效期周期类别
     * 枚举类型：DateCycleType
     */
    @Field("DateCycleType")
    private int dateCycleType;

    /**
     * 参与商家集合（核销商户）
     */
    @Field("JoinShopList")
    private List<JoinShop> joinShopList;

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
     * 默认构造函数
     */
    public CardVoucherRule() {
        joinShopList = new ArrayList<>();
    }

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public Double getReduceMoney() {
        return reduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.reduceMoney = reduceMoney;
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

    public String getDelayEffectiveTime() {
        return delayEffectiveTime;
    }

    public void setDelayEffectiveTime(String delayEffectiveTime) {
        this.delayEffectiveTime = delayEffectiveTime;
    }

    public int getEffectiveDays() {
        return effectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        this.effectiveDays = effectiveDays;
    }

    public String getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(String effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public int getDateCycleType() {
        return dateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        this.dateCycleType = dateCycleType;
    }

    public List<JoinShop> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<JoinShop> joinShopList) {
        this.joinShopList = joinShopList;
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
}
