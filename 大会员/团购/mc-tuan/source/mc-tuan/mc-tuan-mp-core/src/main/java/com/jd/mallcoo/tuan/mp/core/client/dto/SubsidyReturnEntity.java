package com.jd.mallcoo.tuan.mp.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;

/**
 * 补差回退数据
 */
public class SubsidyReturnEntity {

    @Schema(description = "业务补差回退订单号")
    @JsonProperty("SubsidyReturnNo")
    private String subsidyReturnNo;

    @Schema(description = "补差回退金额")
    @JsonProperty("SubsidyReturnAmount")
    private BigDecimal subsidyReturnAmount;

    @Schema(description = "根据比例进行退款（如果需要支付中心自己计算金额，请这个字段传入true）")
    @JsonProperty("ReturnAmountFromProportion")
    private boolean returnAmountFromProportion;

    @Schema(description = "补差回退描述")
    @JsonProperty("SubsidyReturnDescription")
    private String subsidyReturnDescription;

    public String getSubsidyReturnNo() {
        return subsidyReturnNo;
    }

    public void setSubsidyReturnNo(String subsidyReturnNo) {
        this.subsidyReturnNo = subsidyReturnNo;
    }

    public BigDecimal getSubsidyReturnAmount() {
        return subsidyReturnAmount;
    }

    public void setSubsidyReturnAmount(BigDecimal subsidyReturnAmount) {
        this.subsidyReturnAmount = subsidyReturnAmount;
    }

    public boolean isReturnAmountFromProportion() {
        return returnAmountFromProportion;
    }

    public void setReturnAmountFromProportion(boolean returnAmountFromProportion) {
        this.returnAmountFromProportion = returnAmountFromProportion;
    }

    public String getSubsidyReturnDescription() {
        return subsidyReturnDescription;
    }

    public void setSubsidyReturnDescription(String subsidyReturnDescription) {
        this.subsidyReturnDescription = subsidyReturnDescription;
    }
}
