package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.GradeCondition;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GradeConditionUPEntity extends GradeCondition {
    /**
     * 当前会员记录的总值
     */
    private BigDecimal memberTotalValue;

    /**
     * 商户IDs
     */
    private List<Long> shopIds;

    /**
     * 升级备注
     */
    private String upRemark;

    /**
     * 计算结束时间
     */
    private LocalDateTime endTime;

    /**
     * 反选商户IDs
     */
    private List<Long> notShopIds;

    /**
     * 项目IDs
     */
    private List<Long> projectIds;

    /**
     * 反选项目IDs
     */
    private List<Long> notProjectIds;

    public List<Long> getNotShopIds() {
        return notShopIds;
    }

    public void setNotShopIds(List<Long> notShopIds) {
        this.notShopIds = notShopIds;
    }

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }

    public List<Long> getNotProjectIds() {
        return notProjectIds;
    }

    public void setNotProjectIds(List<Long> notProjectIds) {
        this.notProjectIds = notProjectIds;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getUpRemark() {
        return upRemark;
    }

    public void setUpRemark(String upRemark) {
        this.upRemark = upRemark;
    }

    public BigDecimal getMemberTotalValue() {
        return memberTotalValue;
    }


    public void setMemberTotalValue(BigDecimal memberTotalValue) {
        this.memberTotalValue = memberTotalValue;
    }


    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
