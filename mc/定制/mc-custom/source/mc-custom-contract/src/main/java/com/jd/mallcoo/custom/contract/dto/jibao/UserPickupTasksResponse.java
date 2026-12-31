package com.jd.mallcoo.custom.contract.dto.jibao;

public class UserPickupTasksResponse {
    /**
     * 任务类型
     * 1:微信步数
     * 2：新能源消费
     */
    private Integer taskType;
    /**
     * 任务状态
     * 0：未领取任务
     * 1: 已领取任务，未完成任务
     * 2：已领取奖励
     * 3:已完成任务，可以领取奖励
     */
    private Integer status;
    /**
     * 可领取积分值
     */
    private Double point;

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
