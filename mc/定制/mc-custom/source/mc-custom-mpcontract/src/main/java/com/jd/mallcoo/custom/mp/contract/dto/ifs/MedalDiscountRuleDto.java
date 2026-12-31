package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-06-30
 */
public class MedalDiscountRuleDto {

    @JsonProperty("Id")
    private long id;
    /**
     * 规则名称
     */
    @JsonProperty("RuleName")
    private String ruleName;
    /**
     * 模块
     * 1：活动
     * 2:积分换礼
     */
    @JsonProperty("Module")
    private int   module;
    /**
     * 业务ID
     */
    @JsonProperty("BusinessId")
    private long businessId;
    /**
     * 业务标题
     */
    @JsonProperty("BusinessTitle")
    private String  businessTitle;
    /**
     * 是否支持权益叠加
     */
    @JsonProperty("HasDiscountOverlay")
    private boolean hasDiscountOverlay;

    /**
     * 勋章折扣详情
     */
    @JsonProperty("MedalDiscounts")
    private List<MedalDiscountDto> medalDiscounts;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 状态
     * 1：正常
     * 0：冻结
     */
    @JsonProperty("Status")
    private int status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public int getModule() {
        return module;
    }

    public void setModule(int module) {
        this.module = module;
    }

    public long getBusinessId() {
        return businessId;
    }

    public void setBusinessId(long businessId) {
        this.businessId = businessId;
    }

    public String getBusinessTitle() {
        return businessTitle;
    }

    public void setBusinessTitle(String businessTitle) {
        this.businessTitle = businessTitle;
    }

    public boolean isHasDiscountOverlay() {
        return hasDiscountOverlay;
    }

    public void setHasDiscountOverlay(boolean hasDiscountOverlay) {
        this.hasDiscountOverlay = hasDiscountOverlay;
    }

    public List<MedalDiscountDto> getMedalDiscounts() {
        return medalDiscounts;
    }

    public void setMedalDiscounts(List<MedalDiscountDto> medalDiscounts) {
        this.medalDiscounts = medalDiscounts;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
