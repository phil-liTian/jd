package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;

public class TuanActivityGoodsModel {

    @Schema(description = "")
    @JsonProperty("TuanID")
    private Long tuanId;

    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    @Schema(description = "团购分类名称")
    @JsonProperty("CategoryName")
    private String categoryName;

    @Schema(description = "团购类型名称")
    @JsonProperty("TuanTypeName")
    private String tuanTypeName;

    @Schema(description = "团购状态描述")
    @JsonProperty("TuanStatusDesc")
    private String tuanStatusDesc;

    @Schema(description = "状态")
    @JsonProperty("TuanStatus")
    private Integer tuanStatus;

    @Schema(description = "上下架状态描述")
    @JsonProperty("ShelfStatusDesc")
    private String shelfStatusDesc;

    @Schema(description = "上下架状态[1|上架，0|下架]")
    @JsonProperty("ShelfStatus")
    private Integer shelfStatus;

    @Schema(description = "团购价")
    @JsonProperty("TuanPrice")
    private BigDecimal tuanPrice;

    @Schema(description = "当前库存")
    @JsonProperty("TuanStock")
    private Integer tuanStock;

    @Schema(description = "团购时间")
    @JsonProperty("TuanTime")
    private String tuanTime;

    @Schema(description = "团购开始时间")
    @JsonProperty("TuanStartTime")
    private String tuanStartTime;

    @Schema(description = "团购结束时间")
    @JsonProperty("TuanEndTime")
    private String tuanEndTime;

    @Schema(description = "是否参与了本次营销活动")
    @JsonProperty("IsJoined")
    private Boolean isJoined;

    public Long getTuanId() {
        return tuanId;
    }

    public void setTuanId(Long tuanId) {
        this.tuanId = tuanId;
    }

    public String getTuanName() {
        return tuanName;
    }

    public void setTuanName(String tuanName) {
        this.tuanName = tuanName;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getTuanTypeName() {
        return tuanTypeName;
    }

    public void setTuanTypeName(String tuanTypeName) {
        this.tuanTypeName = tuanTypeName;
    }

    public String getTuanStatusDesc() {
        return tuanStatusDesc;
    }

    public void setTuanStatusDesc(String tuanStatusDesc) {
        this.tuanStatusDesc = tuanStatusDesc;
    }

    public Integer getTuanStatus() {
        return tuanStatus;
    }

    public void setTuanStatus(Integer tuanStatus) {
        this.tuanStatus = tuanStatus;
    }

    public String getShelfStatusDesc() {
        return shelfStatusDesc;
    }

    public void setShelfStatusDesc(String shelfStatusDesc) {
        this.shelfStatusDesc = shelfStatusDesc;
    }

    public Integer getShelfStatus() {
        return shelfStatus;
    }

    public void setShelfStatus(Integer shelfStatus) {
        this.shelfStatus = shelfStatus;
    }

    public BigDecimal getTuanPrice() {
        return tuanPrice;
    }

    public void setTuanPrice(BigDecimal tuanPrice) {
        this.tuanPrice = tuanPrice;
    }

    public Integer getTuanStock() {
        return tuanStock;
    }

    public void setTuanStock(Integer tuanStock) {
        this.tuanStock = tuanStock;
    }

    public String getTuanTime() {
        return tuanTime;
    }

    public void setTuanTime(String tuanTime) {
        this.tuanTime = tuanTime;
    }

    public String getTuanStartTime() {
        return tuanStartTime;
    }

    public void setTuanStartTime(String tuanStartTime) {
        this.tuanStartTime = tuanStartTime;
    }

    public String getTuanEndTime() {
        return tuanEndTime;
    }

    public void setTuanEndTime(String tuanEndTime) {
        this.tuanEndTime = tuanEndTime;
    }

    public Boolean getIsJoined() {
        return isJoined;
    }

    public void setIsJoined(Boolean isJoined) {
        this.isJoined = isJoined;
    }
}