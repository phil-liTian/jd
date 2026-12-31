package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class ParkingExtenssion {
    @Schema(description = "是否支持支付宝免密支付")
    @JsonProperty("AllowNoSecPay")
    private boolean allowNoSecPay;

    @Schema(description = "是否支持微信免密支付")
    @JsonProperty("AllowWxNoSecPay")
    private boolean allowWxNoSecPay;

    @Schema(description = "是否允许招行无感停车")
    @JsonProperty("AllowCmbNoSecPay")
    private boolean allowCmbNoSecPay;

    @Schema(description = "是否允许京东无感停车")
    @JsonProperty("AllowJdNoSecPay")
    private boolean allowJdNoSecPay;

    @Schema(description = "是否使用微信免密支付")
    @JsonProperty("CanUseWxSecPay")
    private boolean canUseWxSecPay;

    @Schema(description = "车牌号")
    @JsonProperty("CarNumber")
    private String carNumber;

    @Schema(description = "支付宝车场ID")
    @JsonProperty("AliParkingId")
    private String aliParkingId;

    @Schema(description = "猫酷车场ID")
    @JsonProperty("ParkingId")
    private String parkingId;

    @Schema(description = "计费时长")
    @JsonProperty("ChargingTime")
    private int chargingTime;

    @Schema(description = "京东代扣协议号")
    @JsonProperty("JdNoSecAgrNo")
    private String jdNoSecAgrNo;

    @Schema(description = "停车地点")
    @JsonProperty("ParkPlace")
    private String parkPlace;

    @Schema(description = "车牌颜色")
    @JsonProperty("PlateColor")
    private String plateColor;

    @Schema(description = "停车场名称")
    @JsonProperty("ParkingName")
    private String parkingName;

    @Schema(description = "停车场设备id")
    @JsonProperty("DeviceId")
    private String deviceId;

    @Schema(description = "停车入场Id")
    @JsonProperty("ParkingEntryId")
    private String parkingEntryId;

    @Schema(description = "入场时间")
    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    @Schema(description = "出场时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @Schema(description = "是否支持微信支付分免密支付")
    @JsonProperty("AllowWxPointNosecPay")
    private boolean allowWxPointNosecPay;

    @Schema(description = "是否能使用微信支付分免密支付")
    @JsonProperty("CanUseWxPointNosecPay")
    private boolean canUseWxPointNosecPay;

    @Schema(description = "支付宝进场流水号")
    @JsonProperty("AliSerialNo")
    private String aliSerialNo;

    @Schema(description = "猫酷车牌颜色，后续车牌颜色统一使用这个字段")
    @JsonProperty("PlateColorType")
    private Integer plateColorType;

    @Schema(description = "车场停车费唯一ID，线下停车场Id，如果外部支付渠道需要传入此字段可以传入")
    @JsonProperty("FeeID")
    private String feeID;

    @Schema(description = "缴费后可停留时长（分钟），如果外部支付渠道需要传入此字段可以传入")
    @JsonProperty("DelayTime")
    private int delayTime;
}
