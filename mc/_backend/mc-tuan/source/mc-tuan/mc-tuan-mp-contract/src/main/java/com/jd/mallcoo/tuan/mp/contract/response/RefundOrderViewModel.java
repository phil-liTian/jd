package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "退款单视图模型")
public class RefundOrderViewModel extends RefundOrderDto {

    @Schema(description = "团购分类")
    @JsonProperty("TuanCategoryName")
    private String tuanCategoryName;

    @Schema(description = "退积分状态描述")
    @JsonProperty("ScoreRefundStatusDesc")
    private String scoreRefundStatusDesc;

    @Schema(description = "退金额状态描述")
    @JsonProperty("CashRefundStatusDesc")
    private String cashRefundStatusDesc;

    @Schema(description = "支付渠道描述")
    @JsonProperty("ChannelDesc")
    private String channelDesc;

    @Schema(description = "退款状态描述")
    @JsonProperty("RefundStatusDesc")
    private String refundStatusDesc;

    public String getTuanCategoryName() {
        return tuanCategoryName;
    }

    public void setTuanCategoryName(String tuanCategoryName) {
        this.tuanCategoryName = tuanCategoryName;
    }

    public String getScoreRefundStatusDesc() {
        return scoreRefundStatusDesc;
    }

    public void setScoreRefundStatusDesc(String scoreRefundStatusDesc) {
        this.scoreRefundStatusDesc = scoreRefundStatusDesc;
    }

    public String getCashRefundStatusDesc() {
        return cashRefundStatusDesc;
    }

    public void setCashRefundStatusDesc(String cashRefundStatusDesc) {
        this.cashRefundStatusDesc = cashRefundStatusDesc;
    }

    public String getChannelDesc() {
        return channelDesc;
    }

    public void setChannelDesc(String channelDesc) {
        this.channelDesc = channelDesc;
    }

    public String getRefundStatusDesc() {
        return refundStatusDesc;
    }

    public void setRefundStatusDesc(String refundStatusDesc) {
        this.refundStatusDesc = refundStatusDesc;
    }
}