package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

public class WYDrawLotsRecordRequest extends BasePageRequest {

    @ApiModelProperty(value = "是否中签")
    private Boolean hasWon;

    @ApiModelProperty(value = "用户id")
    private Long userID;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "商品标题")
    private String itemTitle;

    @ApiModelProperty(value = "白名单")
    private Boolean hasWhiteList;

    @ApiModelProperty(value = "申请时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime applyTimeStart;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime applyTimeEnd;

    @ApiModelProperty(value = "中奖时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTimeStart;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTimeEnd;

    public Boolean getHasWon() {
        return hasWon;
    }

    public void setHasWon(Boolean hasWon) {
        this.hasWon = hasWon;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getItemTitle() {
        return itemTitle;
    }

    public void setItemTitle(String itemTitle) {
        this.itemTitle = itemTitle;
    }

    public Boolean getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Boolean hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }

    public LocalDateTime getApplyTimeStart() {
        return applyTimeStart;
    }

    public void setApplyTimeStart(LocalDateTime applyTimeStart) {
        this.applyTimeStart = applyTimeStart;
    }

    public LocalDateTime getApplyTimeEnd() {
        return applyTimeEnd;
    }

    public void setApplyTimeEnd(LocalDateTime applyTimeEnd) {
        this.applyTimeEnd = applyTimeEnd;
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
