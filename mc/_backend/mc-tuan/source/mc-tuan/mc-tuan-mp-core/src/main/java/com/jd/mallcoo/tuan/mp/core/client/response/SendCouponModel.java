package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 多券领取接口
 */
public class SendCouponModel {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "事务ID")
    @JsonProperty("BussinessID")
    private String bussinessId;

    @Schema(description = "追踪ID")
    @JsonProperty("TraceID")
    private String traceId;

    @Schema(description = "投放ID")
    @JsonProperty("PICMID")
    private long picmId;

    @Schema(description = "领券返回状态")
    @JsonProperty("Code")
    private Integer code;

    @Schema(description = "领券返回状态描述")
    @JsonProperty("CodeMsg")
    private String codeMsg;

    @Schema(description = "券ID")
    @JsonProperty("CVIID")
    private long cviId;

    @Schema(description = "券模板ID")
    @JsonProperty("CVRID")
    private long cvrId;

    @Schema(description = "卡券类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "券码展示方式")
    @JsonProperty("ShowType")
    private Integer showType;

    @Schema(description = "验证码（当前正在使用的码）")
    @JsonProperty("VCode")
    private String vCode;

    @Schema(description = "券平台自己的码")
    @JsonProperty("PlatformVCode")
    private String platformVCode;

    @Schema(description = "券中心生成的唯一码")
    @JsonProperty("CenterVCode")
    private String centerVCode;

    @Schema(description = "启用时间")
    @JsonProperty("EnableTime")
    private LocalDateTime enableTime;

    @Schema(description = "过期时间")
    @JsonProperty("OverdueTime")
    private LocalDateTime overdueTime;

    @Schema(description = "券平台类别")
    @JsonProperty("PlatformType")
    private Integer platformType;

    @Schema(description = "券发放结果")
    @JsonProperty("SendResult")
    private Integer sendResult;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getBussinessId() {
        return bussinessId;
    }

    public void setBussinessId(String bussinessId) {
        this.bussinessId = bussinessId;
    }

    public String getTraceId() {
        return traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
    }

    public long getPicmId() {
        return picmId;
    }

    public void setPicmId(long picmId) {
        this.picmId = picmId;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getCodeMsg() {
        return codeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        this.codeMsg = codeMsg;
    }

    public long getCviId() {
        return cviId;
    }

    public void setCviId(long cviId) {
        this.cviId = cviId;
    }

    public long getCvrId() {
        return cvrId;
    }

    public void setCvrId(long cvrId) {
        this.cvrId = cvrId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getShowType() {
        return showType;
    }

    public void setShowType(Integer showType) {
        this.showType = showType;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public String getPlatformVCode() {
        return platformVCode;
    }

    public void setPlatformVCode(String platformVCode) {
        this.platformVCode = platformVCode;
    }

    public String getCenterVCode() {
        return centerVCode;
    }

    public void setCenterVCode(String centerVCode) {
        this.centerVCode = centerVCode;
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

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getSendResult() {
        return sendResult;
    }

    public void setSendResult(Integer sendResult) {
        this.sendResult = sendResult;
    }
}