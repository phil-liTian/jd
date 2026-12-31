package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 分账明细导出查询Model
 */
public class ShareProfitListQueryModel {

    @Schema(description = "商场Id")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private String tuanId;

    @Schema(description = "下单开始时间")
    @JsonProperty("BeginOrderTime")
    private String beginOrderTime;

    @Schema(description = "下单结束时间")
    @JsonProperty("EndOrderTime")
    private String endOrderTime;

    @Schema(description = "支付开始时间")
    @JsonProperty("BeginPayTime")
    private String beginPayTime;

    @Schema(description = "支付结束时间")
    @JsonProperty("EndPayTime")
    private String endPayTime;

    @Schema(description = "分账完成开始时间")
    @JsonProperty("BeginShareSuccessTime")
    private String beginShareSuccessTime;

    @Schema(description = "分账完成结束时间")
    @JsonProperty("EndShareSuccessTime")
    private String endShareSuccessTime;

    @Schema(description = "订单编号")
    @JsonProperty("TuanOrderId")
    private String tuanOrderId;

    @Schema(description = "手机号")
    @JsonProperty("UserMobile")
    private String userMobile;

    @Schema(description = "用户Id")
    @JsonProperty("UserId")
    private String userId;

    @Schema(description = "分账状态")
    @JsonProperty("ShareStatus")
    private String shareStatus;

    @Schema(description = "是否可提现")
    @JsonProperty("WithdrawStatus")
    private String withdrawStatus;

    @Schema(description = "分账资金解冻状态")
    @JsonProperty("CouponStatus")
    private String couponStatus;

    @Schema(description = "团购分账单号")
    @JsonProperty("TuanShareOrderId")
    private String tuanShareOrderId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getTuanId() {
        return tuanId;
    }

    public void setTuanId(String tuanId) {
        this.tuanId = tuanId;
    }

    public String getBeginOrderTime() {
        return beginOrderTime;
    }

    public void setBeginOrderTime(String beginOrderTime) {
        this.beginOrderTime = beginOrderTime;
    }

    public String getEndOrderTime() {
        return endOrderTime;
    }

    public void setEndOrderTime(String endOrderTime) {
        this.endOrderTime = endOrderTime;
    }

    public String getBeginPayTime() {
        return beginPayTime;
    }

    public void setBeginPayTime(String beginPayTime) {
        this.beginPayTime = beginPayTime;
    }

    public String getEndPayTime() {
        return endPayTime;
    }

    public void setEndPayTime(String endPayTime) {
        this.endPayTime = endPayTime;
    }

    public String getBeginShareSuccessTime() {
        return beginShareSuccessTime;
    }

    public void setBeginShareSuccessTime(String beginShareSuccessTime) {
        this.beginShareSuccessTime = beginShareSuccessTime;
    }

    public String getEndShareSuccessTime() {
        return endShareSuccessTime;
    }

    public void setEndShareSuccessTime(String endShareSuccessTime) {
        this.endShareSuccessTime = endShareSuccessTime;
    }

    public String getTuanOrderId() {
        return tuanOrderId;
    }

    public void setTuanOrderId(String tuanOrderId) {
        this.tuanOrderId = tuanOrderId;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getShareStatus() {
        return shareStatus;
    }

    public void setShareStatus(String shareStatus) {
        this.shareStatus = shareStatus;
    }

    public String getWithdrawStatus() {
        return withdrawStatus;
    }

    public void setWithdrawStatus(String withdrawStatus) {
        this.withdrawStatus = withdrawStatus;
    }

    public String getCouponStatus() {
        return couponStatus;
    }

    public void setCouponStatus(String couponStatus) {
        this.couponStatus = couponStatus;
    }

    public String getTuanShareOrderId() {
        return tuanShareOrderId;
    }

    public void setTuanShareOrderId(String tuanShareOrderId) {
        this.tuanShareOrderId = tuanShareOrderId;
    }
}