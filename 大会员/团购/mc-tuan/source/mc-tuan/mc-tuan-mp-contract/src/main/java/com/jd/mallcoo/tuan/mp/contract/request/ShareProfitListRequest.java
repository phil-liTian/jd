package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class ShareProfitListRequest {

    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    @Schema(description = "商场Id")
    private Long mallID;

    /**
     * 团购Id
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购Id")
    private String tuanId;

    /**
     * 下单开始时间
     */
    @JsonProperty("BeginOrderTime")
    @Schema(description = "下单开始时间")
    private String beginOrderTime;

    /**
     * 下单结束时间
     */
    @JsonProperty("EndOrderTime")
    @Schema(description = "下单结束时间")
    private String endOrderTime;

    /**
     * 支付开始时间
     */
    @JsonProperty("BeginPayTime")
    @Schema(description = "支付开始时间")
    private String beginPayTime;

    /**
     * 支付结束时间
     */
    @JsonProperty("EndPayTime")
    @Schema(description = "支付结束时间")
    private String endPayTime;

    /**
     * 分账完成开始时间
     */
    @JsonProperty("BeginShareSuccessTime")
    @Schema(description = "分账完成开始时间")
    private String beginShareSuccessTime;

    /**
     * 分账完成结束时间
     */
    @JsonProperty("EndShareSuccessTime")
    @Schema(description = "分账完成结束时间")
    private String endShareSuccessTime;

    /**
     * 订单编号
     */
    @JsonProperty("TuanOrderId")
    @Schema(description = "订单编号")
    private String tuanOrderId;

    /**
     * 手机号
     */
    @JsonProperty("UserMobile")
    @Schema(description = "手机号")
    private String userMobile;

    /**
     * 用户Id
     */
    @JsonProperty("UserId")
    @Schema(description = "用户Id")
    private String userId;

    /**
     * 分账状态
     */
    @JsonProperty("ShareStatus")
    @Schema(description = "分账状态")
    private Integer shareStatus;

    /**
     * 是否可提现
     */
    @JsonProperty("WithdrawStatus")
    @Schema(description = "是否可提现")
    private Integer withdrawStatus;

    /**
     * 分账资金解冻状态
     */
    @JsonProperty("CouponStatus")
    @Schema(description = "分账资金解冻状态")
    private Integer couponStatus;

    /**
     * 团购分账单号
     */
    @JsonProperty("TuanShareOrderId")
    @Schema(description = "团购分账单号")
    private String tuanShareOrderId;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    /**
     * 每页条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页条数")
    private Integer pageSize;

    public ShareProfitListRequest() {
        this.pageIndex = 1;
        this.pageSize = 10;
    }
}