package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 投放券
 * @author mallcoo
 */
public class PutInCoupon {
    
    /**
     * 券投放ID
     */
    @Field("PutID")
    private Long putId;
    
    /**
     * 券编码
     */
    @Field("RuleID")
    private Long ruleId;
    
    /**
     * 券名称
     */
    @Field("Name")
    private String name;
    
    /**
     * 库存
     */
    @Field("StoreCount")
    private Integer storeCount;
    
    /**
     * 可用
     */
    @Field("StoreOverCount")
    private Integer storeOverCount;
    
    /**
     * 投放量
     */
    @Field("PutInCount")
    private Integer putInCount;
    
    /**
     * 修改的投放量
     */
    @Field("UpdatePutInCount")
    private Integer updatePutInCount;
    
    /**
     * 剩余量
     */
    @Field("RemainCount")
    private Integer remainCount;
    
    /**
     * 发放方
     */
    @Field("MallOrShopName")
    private String mallOrShopName;
    
    /**
     * 是否支持口令验证
     */
    @Field("IsPwdForVerify")
    private Boolean isPwdForVerify;
    
    /**
     * 派发数量
     */
    @Field("RewardCount")
    private Integer rewardCount;
    
    /**
     * 有效期
     */
    @Field("YXQ")
    private String yxq;
    
    /**
     * 第三方项目ID
     */
    @Field("ThirdPartyItemID")
    private Integer thirdPartyItemId;

    public Long getPutId() {
        return putId;
    }

    public void setPutId(Long putId) {
        this.putId = putId;
    }

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(Integer storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public Integer getPutInCount() {
        return putInCount;
    }

    public void setPutInCount(Integer putInCount) {
        this.putInCount = putInCount;
    }

    public Integer getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(Integer updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }

    public Integer getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(Integer remainCount) {
        this.remainCount = remainCount;
    }

    public String getMallOrShopName() {
        return mallOrShopName;
    }

    public void setMallOrShopName(String mallOrShopName) {
        this.mallOrShopName = mallOrShopName;
    }

    public Boolean getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(Boolean isPwdForVerify) {
        this.isPwdForVerify = isPwdForVerify;
    }

    public Integer getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(Integer rewardCount) {
        this.rewardCount = rewardCount;
    }

    public String getYxq() {
        return yxq;
    }

    public void setYxq(String yxq) {
        this.yxq = yxq;
    }

    public Integer getThirdPartyItemId() {
        return thirdPartyItemId;
    }

    public void setThirdPartyItemId(Integer thirdPartyItemId) {
        this.thirdPartyItemId = thirdPartyItemId;
    }
}