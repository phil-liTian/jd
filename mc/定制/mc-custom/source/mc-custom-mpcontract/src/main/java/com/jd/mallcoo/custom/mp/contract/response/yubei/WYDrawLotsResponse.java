package com.jd.mallcoo.custom.mp.contract.response.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class WYDrawLotsResponse extends BaseDto {

    @ApiModelProperty(value = "商品编号")
    private String itemNo;

    @ApiModelProperty(value = "商品标题")
    private String title;

    @ApiModelProperty(value = "库存")
    private Integer storeCount;

    @ApiModelProperty(value = "一级规格名")
    private String oneSpecName;

    @ApiModelProperty(value = "二级规格名")
    private String twoSpecName;

    @ApiModelProperty(value = "商品规格")
    private List<DrawLotsGoodsSpecModel> goodsSpecModelList;

    @ApiModelProperty(value = "权重")
    private int rank;

    @ApiModelProperty(value = "是否支持白名单")
    private Boolean hasWhiteList;

    @ApiModelProperty(value = "展示开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;

    @ApiModelProperty(value = "展示结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime showEndTime;

    @ApiModelProperty(value = "预约开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    @ApiModelProperty(value = "预约结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    @ApiModelProperty(value = "开奖时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTime;

    @ApiModelProperty(value = "上架状态 0:下架  1:上架 ")
    private Integer status;

    @ApiModelProperty(value = "状态")
    private int drawStatus;

    public String getItemNo() {
        return itemNo;
    }

    public void setItemNo(String itemNo) {
        this.itemNo = itemNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public String getOneSpecName() {
        return oneSpecName;
    }

    public void setOneSpecName(String oneSpecName) {
        this.oneSpecName = oneSpecName;
    }

    public String getTwoSpecName() {
        return twoSpecName;
    }

    public void setTwoSpecName(String twoSpecName) {
        this.twoSpecName = twoSpecName;
    }

    public List<DrawLotsGoodsSpecModel> getGoodsSpecModelList() {
        return goodsSpecModelList;
    }

    public void setGoodsSpecModelList(List<DrawLotsGoodsSpecModel> goodsSpecModelList) {
        this.goodsSpecModelList = goodsSpecModelList;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public Boolean getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Boolean hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getDrawTime() {
        return drawTime;
    }

    public void setDrawTime(LocalDateTime drawTime) {
        this.drawTime = drawTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getDrawStatus() {
        return drawStatus;
    }

    public void setDrawStatus(int drawStatus) {
        this.drawStatus = drawStatus;
    }
}
