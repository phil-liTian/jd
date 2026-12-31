package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;

public class PutInCouponDto {
    /**
     * 券
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 券投放ID
     */
    @JsonProperty(value = "PutID")
    private long putID ;

    /**
     * 券编码
     */
    @JsonProperty(value = "RuleID")
    private long ruleID ;
    /**
     * 投放量
     */
    @JsonProperty(value = "PutInCount")
    private int putInCount ;

    /**
     * 派发数量
     * 单次派发数量
     */
    @JsonProperty(value = "RewardCount")
    private int rewardCount ;
    /**
     * 剩余量
     */
    @JsonProperty(value = "RemainCount")
    private int remainCount;
    /**
     * 券类型
     */
    @JsonProperty(value = "Type")
    private int type;
    /**
     * 更新投放量
     */
    @JsonProperty(value = "UpdatePutInCount")
    private int updatePutInCount;
    /**
     * 是否删除
     */
    @JsonProperty(value = "HasDel")
    private boolean hasDel;

    //region 券信息更新
    /**
     * 库存
     */
    @JsonProperty(value = "StoreCount")
    private int storeCount ;

    /**
     * 可用
     */
    @JsonProperty(value = "StoreOverCount")
    private int storeOverCount ;
    /**
     * 券类型
     */
    @JsonProperty(value = "TypeName")
    private String typeName;
    //endregion

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public boolean isHasDel() {
        return hasDel;
    }

    public void setHasDel(boolean hasDel) {
        this.hasDel = hasDel;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public int getPutInCount() {
        return putInCount;
    }

    public void setPutInCount(int putInCount) {
        this.putInCount = putInCount;
    }

    public int getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(int rewardCount) {
        this.rewardCount = rewardCount;
    }

    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(int updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }
}
