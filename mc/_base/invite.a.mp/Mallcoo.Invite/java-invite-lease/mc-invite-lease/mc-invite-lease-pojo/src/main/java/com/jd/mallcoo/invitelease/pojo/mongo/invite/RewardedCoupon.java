package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 奖励券
 * @author mallcoo
 */
public class RewardedCoupon {
    
    /**
     * 规则ID
     */
    @Field("RuleID")
    private Long ruleId;
    
    /**
     * 投放ID
     */
    @Field("PutID")
    private Long putId;
    
    /**
     * 券名称
     */
    @Field("Name")
    private String name;
    
    /**
     * 奖励数量
     */
    @Field("Count")
    private Integer count;
    
    /**
     * 券列表
     */
    @Field("CouponList")
    private java.util.List<Coupon> couponList;

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public Long getPutId() {
        return putId;
    }

    public void setPutId(Long putId) {
        this.putId = putId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public java.util.List<Coupon> getCouponList() {
        return couponList;
    }

    public void setCouponList(java.util.List<Coupon> couponList) {
        this.couponList = couponList;
    }
}