package com.jd.mallcoo.custom.contract.dto.shangjia;

import cn.hutool.core.date.DateTime;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

public class ParkDiscountCouponInfoModel {
    @JsonProperty("CouponID")
    private Long couponID;

    @JsonProperty("CouponName")
    private String couponName;

    @JsonProperty("CouponRuleNo")
    private String couponRuleNo;

    @JsonProperty("CouponSubtitle")
    private String  couponSubtitle;

    @JsonProperty("CouponType")
    private int couponType;

    @JsonProperty("VCode")
    private String vCode;

    @JsonProperty("EnableTime")
    private LocalDateTime enableTime;
    @JsonProperty("OverdueTime")
    private LocalDateTime overdueTime;

    @JsonProperty("PartTimeList")
    private List<Integer> PartTimeList;

    @JsonProperty("DPTList")
    private List<ParkDiscountCouponDPTModel> dPTList;

    @JsonProperty("CouponDesc")
    private String couponDesc;

    @JsonProperty("ReduceMoney")
    private Double reduceMoney;

    @JsonProperty("Deductible")
    private Double deductible;

    @JsonProperty("DiscountAmount")
    private Double discountAmount;

    @JsonProperty("InsteadMoney")
    private Double insteadMoney;

    @JsonProperty("InsteadTime")
    private Long insteadTime;

    @JsonProperty("ExchangeInfo")
    private String exchangeInfo;
    
    @JsonProperty("PromotionInfo")
    private String promotionInfo;

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponRuleNo() {
        return couponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.couponRuleNo = couponRuleNo;
    }

    public String getCouponSubtitle() {
        return couponSubtitle;
    }

    public void setCouponSubtitle(String couponSubtitle) {
        this.couponSubtitle = couponSubtitle;
    }

    public int getCouponType() {
        return couponType;
    }

    public void setCouponType(int couponType) {
        this.couponType = couponType;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public List<ParkDiscountCouponDPTModel> getdPTList() {
        return dPTList;
    }

    public void setdPTList(List<ParkDiscountCouponDPTModel> dPTList) {
        this.dPTList = dPTList;
    }

    public String getCouponDesc() {
        return couponDesc;
    }

    public void setCouponDesc(String couponDesc) {
        this.couponDesc = couponDesc;
    }

    public Double getReduceMoney() {
        return reduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.reduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return deductible;
    }

    public void setDeductible(Double deductible) {
        this.deductible = deductible;
    }

    public Double getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        this.discountAmount = discountAmount;
    }

    public Double getInsteadMoney() {
        return insteadMoney;
    }

    public void setInsteadMoney(Double insteadMoney) {
        this.insteadMoney = insteadMoney;
    }

    public Long getInsteadTime() {
        return insteadTime;
    }

    public void setInsteadTime(Long insteadTime) {
        this.insteadTime = insteadTime;
    }

    public String getExchangeInfo() {
        return exchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        this.exchangeInfo = exchangeInfo;
    }

    public String getPromotionInfo() {
        return promotionInfo;
    }

    public void setPromotionInfo(String promotionInfo) {
        this.promotionInfo = promotionInfo;
    }
}
