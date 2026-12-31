package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * PopTuanListResponse
 */
public class PopTuanListResponse {

    @Schema(description = "")
    @JsonProperty("ID")
    private long id;

    @Schema(description = "")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    @Schema(description = "团购开始时间")
    @JsonProperty("BeginTime")
    private LocalDateTime beginTime;

    @Schema(description = "团购结束时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @Schema(description = "展示开始时间")
    @JsonProperty("ShowBeginTime")
    private LocalDateTime showBeginTime;

    @Schema(description = "展示结束时间")
    @JsonProperty("ShowEndTime")
    private LocalDateTime showEndTime;

    @Schema(description = "类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "分类Id")
    @JsonProperty("CategoryId")
    private long categoryId;

    @Schema(description = "库存")
    @JsonProperty("Stock")
    private int stock;

    @Schema(description = "大图")
    @JsonProperty("BigImage")
    private String bigImage;

    @Schema(description = "小图")
    @JsonProperty("SmallImage")
    private String smallImage;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "上下架状态[1|上架，0|下架]")
    @JsonProperty("ShelfStatus")
    private Integer shelfStatus;

    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    @Schema(description = "团购价")
    @JsonProperty("Price")
    private BigDecimal price;

    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;

    @Schema(description = "拼主价")
    @JsonProperty("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getTuanName() {
        return tuanName;
    }

    public void setTuanName(String tuanName) {
        this.tuanName = tuanName;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getShowBeginTime() {
        return showBeginTime;
    }

    public void setShowBeginTime(LocalDateTime showBeginTime) {
        this.showBeginTime = showBeginTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public int getStock() {
        return stock;
    }

    public void setStock(int stock) {
        this.stock = stock;
    }

    public String getBigImage() {
        return bigImage;
    }

    public void setBigImage(String bigImage) {
        this.bigImage = bigImage;
    }

    public String getSmallImage() {
        return smallImage;
    }

    public void setSmallImage(String smallImage) {
        this.smallImage = smallImage;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getShelfStatus() {
        return shelfStatus;
    }

    public void setShelfStatus(Integer shelfStatus) {
        this.shelfStatus = shelfStatus;
    }

    public BigDecimal getMarketPrice() {
        return marketPrice;
    }

    public void setMarketPrice(BigDecimal marketPrice) {
        this.marketPrice = marketPrice;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public BigDecimal getGroupPrice() {
        return groupPrice;
    }

    public void setGroupPrice(BigDecimal groupPrice) {
        this.groupPrice = groupPrice;
    }

    public BigDecimal getGroupMasterPrice() {
        return groupMasterPrice;
    }

    public void setGroupMasterPrice(BigDecimal groupMasterPrice) {
        this.groupMasterPrice = groupMasterPrice;
    }
}