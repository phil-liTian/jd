package com.jd.mallcoo.custom.contract.dto.yubei;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class WYDrawLotsListResponse {

    @ApiModelProperty(value = "ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "标题")
    private String title;

    @ApiModelProperty(value = "预约开始时间")
    private LocalDateTime startTime;

    @ApiModelProperty(value = "预约结束时间")
    private LocalDateTime endTime;

    @ApiModelProperty(value = "预约时间")
    private String timeStr;

    @ApiModelProperty(value = "库存")
    private Integer storeCount;

    @ApiModelProperty(value = "列表图片")
    private String image;

    @ApiModelProperty(value = "状态:0/未过期;1/已过期")
    private int statusCode;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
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

    public String getTimeStr() {
        return timeStr;
    }

    public void setTimeStr(String timeStr) {
        this.timeStr = timeStr;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public int getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(int statusCode) {
        this.statusCode = statusCode;
    }
}