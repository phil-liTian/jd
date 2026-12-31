package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.UUID;

public class CheckInPointModel {
    @Field(value = "PointId")
    private String pointId;
    @Field(value = "PointName")
    private String pointName;
    @Field(value = "Remark")
    private String remark;

    /**
     * 打卡点状态
     * TaskStatusEnum
     * 1:启用
     * 2:禁用
     * 3:删除
     */
    @Field(value = "PointStatus")
    private Integer pointStatus;

    @Field(value = "TimeStamp")
    private long timeStamp;

    public CheckInPointModel(String specName) {
        this.setPointId(UUID.randomUUID().toString());
        this.setPointName(specName);
        this.setPointStatus(TaskStatusEnum.NORMAL.getCode());
        this.timeStamp = DateTimeUtil.getCurrentTimeStampOfSec();
    }
    public CheckInPointModel() {
        this.setPointId(UUID.randomUUID().toString());
        this.timeStamp = DateTimeUtil.getCurrentTimeStampOfSec();
    }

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

    public long getTimeStamp() {
        return timeStamp;
    }

    public void setTimeStamp(long timeStamp) {
        this.timeStamp = timeStamp;
    }
}
