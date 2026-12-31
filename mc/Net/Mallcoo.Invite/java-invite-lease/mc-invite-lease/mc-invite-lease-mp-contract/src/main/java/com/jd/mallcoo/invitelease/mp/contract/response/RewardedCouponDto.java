package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 奖励券DTO
 * @author mallcoo
 */
@Schema(description = "奖励券DTO")
public class RewardedCouponDto extends BaseDTO {

    @Schema(description = "规则ID")
    @JsonProperty("RuleID")
    private Long ruleId;

    @Schema(description = "投放ID")
    @JsonProperty("PutID")
    private Long putId;

    @Schema(description = "券名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "奖励数量")
    @JsonProperty("Count")
    private Integer count;

    @Schema(description = "券列表")
    @JsonProperty("CouponList")
    private List<CouponDto> couponList;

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

    public List<CouponDto> getCouponList() {
        return couponList;
    }

    public void setCouponList(List<CouponDto> couponList) {
        this.couponList = couponList;
    }
}