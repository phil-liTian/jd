package com.jd.mallcoo.custom.pojo.mongo.custom.suning;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 10:28
 * @desc : 叠加券配置
 */

@Document(value = "StackingCouponConfig")
public class StackingCouponConfig extends BaseMallIdEntity {

    /**
     *  券规则ID
     */
    private long ruleID;

    /**
     * 券编号
     */
    private String ruleNo;

    /**
     * 券类型
     */
    private Integer type;

    /**
     * 券类型
     */
    private String typeName;

    /**
     * 券名称
     */
    private String couponName;

    /**
     * 券名称
     */
    private String subName;

    /**
     * 发放方
     */
    private String mallOrShopName;

    /**
     * 是否可叠加
     */
    private Boolean canStack = true;


    /**
     * 单次可叠加使用张数
     */
    private Integer stackableNum = 1;

    /**
     * 有效期类型 false:指定有效期 true:永久有效
     */
    private Boolean periodType;

    /**
     * 启用开始时间
     */
    private LocalDateTime startTime;

    /**
     * 启用结束时间
     */
    private LocalDateTime endTime;

    public long getRuleID() {
        return ruleID;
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

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getSubName() {
        return subName;
    }

    public void setSubName(String subName) {
        this.subName = subName;
    }

    public String getMallOrShopName() {
        return mallOrShopName;
    }

    public void setMallOrShopName(String mallOrShopName) {
        this.mallOrShopName = mallOrShopName;
    }

    public Integer getStackableNum() {
        return stackableNum;
    }

    public void setStackableNum(Integer stackableNum) {
        this.stackableNum = stackableNum;
    }

    public Boolean getPeriodType() {
        return periodType;
    }

    public void setPeriodType(Boolean periodType) {
        this.periodType = periodType;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Boolean getCanStack() {
        return canStack;
    }

    public void setCanStack(Boolean canStack) {
        this.canStack = canStack;
    }
}
