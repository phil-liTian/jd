package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class WYDrawLotsRequest extends BasePageRequest {

    @ApiModelProperty(value = "商品标题")
    private String title;

    @ApiModelProperty(value = "白名单")
    private Integer hasWhiteList;

    @ApiModelProperty(value = "上架状态")
    private Integer status;

    @ApiModelProperty(value = "展示时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showTimeStart;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showTimeEnd;

    @ApiModelProperty(value = "预约时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime subscribeTimeStart;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime subscribeTimeEnd;

    @ApiModelProperty(value = "开奖时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTimeStart;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTimeEnd;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Integer hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getShowTimeStart() {
        return showTimeStart;
    }

    public void setShowTimeStart(LocalDateTime showTimeStart) {
        this.showTimeStart = showTimeStart;
    }

    public LocalDateTime getShowTimeEnd() {
        return showTimeEnd;
    }

    public void setShowTimeEnd(LocalDateTime showTimeEnd) {
        this.showTimeEnd = showTimeEnd;
    }

    public LocalDateTime getSubscribeTimeStart() {
        return subscribeTimeStart;
    }

    public void setSubscribeTimeStart(LocalDateTime subscribeTimeStart) {
        this.subscribeTimeStart = subscribeTimeStart;
    }

    public LocalDateTime getSubscribeTimeEnd() {
        return subscribeTimeEnd;
    }

    public void setSubscribeTimeEnd(LocalDateTime subscribeTimeEnd) {
        this.subscribeTimeEnd = subscribeTimeEnd;
    }

    public LocalDateTime getDrawTimeStart() {
        return drawTimeStart;
    }

    public void setDrawTimeStart(LocalDateTime drawTimeStart) {
        this.drawTimeStart = drawTimeStart;
    }

    public LocalDateTime getDrawTimeEnd() {
        return drawTimeEnd;
    }

    public void setDrawTimeEnd(LocalDateTime drawTimeEnd) {
        this.drawTimeEnd = drawTimeEnd;
    }
}
