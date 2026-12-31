package com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class ReceiverRecordListRequest extends BasePageRequest {
    /**
     * 活动ID
     */
    @JsonProperty(value = "ActivityId")
    private long activityId;
    /**
     * 领取人昵称
     * 会员卡号
     * 用户id
     */
    @JsonProperty(value = "Receiver")
    private String receiver;
    /**
     * 分享人昵称
     * 会员卡号
     * 用户id
     */
    @JsonProperty(value = "Sharer")
    private String sharer;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="receiveTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "ReceiveTimeStart")
    private LocalDateTime receiveTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="receiveTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "ReceiveTimeEnd")
    private LocalDateTime receiveTimeEnd;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="useTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "UseTimeStart")
    private LocalDateTime useTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="useTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "UseTimeEnd")
    private LocalDateTime useTimeEnd;

    /**
     * 领取状态
     * 1：正常
     * 0：待领取
     */
    @JsonProperty(value = "ReceiverStatus")
    private Integer receiverStatus;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getReceiver() {
        return receiver;
    }

    public void setReceiver(String receiver) {
        this.receiver = receiver;
    }

    public String getSharer() {
        return sharer;
    }

    public void setSharer(String sharer) {
        this.sharer = sharer;
    }

    public LocalDateTime getReceiveTimeStart() {
        return receiveTimeStart;
    }

    public void setReceiveTimeStart(LocalDateTime receiveTimeStart) {
        this.receiveTimeStart = receiveTimeStart;
    }

    public LocalDateTime getReceiveTimeEnd() {
        return receiveTimeEnd;
    }

    public void setReceiveTimeEnd(LocalDateTime receiveTimeEnd) {
        this.receiveTimeEnd = receiveTimeEnd;
    }

    public LocalDateTime getUseTimeStart() {
        return useTimeStart;
    }

    public void setUseTimeStart(LocalDateTime useTimeStart) {
        this.useTimeStart = useTimeStart;
    }

    public LocalDateTime getUseTimeEnd() {
        return useTimeEnd;
    }

    public void setUseTimeEnd(LocalDateTime useTimeEnd) {
        this.useTimeEnd = useTimeEnd;
    }

    public Integer getReceiverStatus() {
        return receiverStatus;
    }

    public void setReceiverStatus(Integer receiverStatus) {
        this.receiverStatus = receiverStatus;
    }
}
