package com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026/1/15
 */
public class XingdongExchangeRecordPageListRequest extends BasePageRequest {

    /**
     * 活动ID
     */
    @JsonProperty(value = "ActivityId")
    private Long activityId;

    /**
     * 权益ID
     */
    @JsonProperty(value = "RightsId")
    private Long rightsId;

    /**
     * 权益分类ID
     */
    @JsonProperty(value = "RightsCategoryId")
    private Long rightsCategoryId;

    /**
     * 关键字
     */
    @JsonProperty(value = "Keyword")
    private String keyword;

    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;

    /**
     * 发券状态
     */
    @JsonProperty(value = "SendCouponStatus")
    private Integer sendCouponStatus;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间", name = "TimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeStart")
    private LocalDateTime timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间", name = "TimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeEnd")
    private LocalDateTime timeEnd;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Long getRightsId() {
        return rightsId;
    }

    public void setRightsId(Long rightsId) {
        this.rightsId = rightsId;
    }

    public Long getRightsCategoryId() {
        return rightsCategoryId;
    }

    public void setRightsCategoryId(Long rightsCategoryId) {
        this.rightsCategoryId = rightsCategoryId;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(Integer sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public LocalDateTime getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDateTime timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDateTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDateTime timeEnd) {
        this.timeEnd = timeEnd;
    }
}