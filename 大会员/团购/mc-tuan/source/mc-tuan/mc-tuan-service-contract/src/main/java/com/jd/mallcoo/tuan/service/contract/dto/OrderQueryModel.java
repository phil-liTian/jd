package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class OrderQueryModel {
    @JsonProperty("MallId")
    private Long mallId;

    @JsonProperty("BeginCreateTime")
    private LocalDateTime beginCreateTime;

    @JsonProperty("EndCreateTime")
    private LocalDateTime endCreateTime;

    @JsonProperty("BeginPayTime")
    private LocalDateTime beginPayTime;

    @JsonProperty("EndPayTime")
    private LocalDateTime endPayTime;

    @JsonProperty("Id")
    private String id;

    @JsonProperty("TuanId")
    private String tuanId;

    @JsonProperty("OrderStatus")
    private String orderStatus;

    @JsonProperty("PayType")
    private String payType;

    @JsonProperty("Keyword")
    private String keyword;

    @JsonProperty("OrderName")
    private String orderName;

    @JsonProperty("TuanType")
    private String tuanType;

    @JsonProperty("GroupStatus")
    private String groupStatus;

    @JsonProperty("ScoreStatus")
    private String scoreStatus;

    @JsonProperty("ActivityId")
    @Schema(description = "活动Id")
    private String activityId;

    @JsonProperty("GId")
    @Schema(description = "拼单Id")
    private String gId;

    @JsonProperty("UserId")
    @Schema(description = "用户Id")
    private String userId;

    @JsonProperty("SendCouponStatus")
    @Schema(description = "发券状态")
    private String sendCouponStatus;
}