package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 分账明细导出查询Model
 */
@Data
public class ShareProfitListQueryModel {

    @Schema(description = "商场Id")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private Long tuanId;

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
    private Integer shareStatus;

    @Schema(description = "是否可提现")
    @JsonProperty("WithdrawStatus")
    private Integer withdrawStatus;

    @Schema(description = "分账资金解冻状态")
    @JsonProperty("CouponStatus")
    private Integer couponStatus;

    @Schema(description = "团购分账单号")
    @JsonProperty("TuanShareOrderId")
    private String tuanShareOrderId;

}