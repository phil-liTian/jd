package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

public class CheckInPointModelDto {
    @ApiModelProperty(value = "打卡点编号")
    private String pointId;

    @ApiModelProperty(value = "打卡点名称")
    private String pointName;
    @ApiModelProperty(value = "备注")
    private String remark;
    /**
     * 打卡点状态
     * TaskStatusEnum
     * 1:启用
     * 2:禁用
     * 3:删除
     */
    @ApiModelProperty(value = "打卡点状态，TaskStatusEnum 1:启用 2:禁用 3:删除")
    private Integer pointStatus;

    @ApiModelProperty(value = "是否已打卡")
    private boolean isCheckIn;

    @ApiModelProperty(value = "时间戳")
    private long timeStamp;

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

    public Integer getPointStatus() {
        return pointStatus;
    }

    public void setPointStatus(Integer pointStatus) {
        this.pointStatus = pointStatus;
    }

    public boolean isCheckIn() {
        return isCheckIn;
    }

    public void setCheckIn(boolean checkIn) {
        isCheckIn = checkIn;
    }

    public long getTimeStamp() {
        return timeStamp;
    }

    public void setTimeStamp(long timeStamp) {
        this.timeStamp = timeStamp;
    }
}
