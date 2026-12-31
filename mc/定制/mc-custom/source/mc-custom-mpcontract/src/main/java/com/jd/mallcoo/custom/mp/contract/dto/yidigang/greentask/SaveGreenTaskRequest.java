package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;

public class SaveGreenTaskRequest extends IdRequest {
    /**
     * 任务开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 任务结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")

    private LocalDateTime end;
    /**
     * 任务名称
     */

    private String name;
    /**
     * 1:写字楼认证
     * 2:助力分享
     * 3:绿色步数
     * 4:绿色消费
     * 5:打卡任务
     * 6:报名活动
     */
    private Integer taskType;

    /**
     * 写字楼认证任务
     */
    private OfficeSpaceTask officeSpaceTask;
    /**
     * 助力分享
     */
    private ShareTask shareTask;
    /**
     * 绿色步数
     */
    private StepTask stepTask;
    /**
     * 绿色消费
     */
    private ConsumerTask consumerTask;
    /**
     * 打卡任务
     */
    private ClockTask clockTask;
    /**
     * 活动报名
     */
    private ActivityTask activityTask;

    /**
     * 访问任务
     */
    private VisitTask visitTask;

    public VisitTask getVisitTask() {
        return visitTask;
    }

    public void setVisitTask(VisitTask visitTask) {
        this.visitTask = visitTask;
    }

    public BaseGreenTask getTask() {
        switch (taskType) {
            case 1:
                return officeSpaceTask;
            case 2:
                return shareTask;
            case 3:
                return stepTask;
            case 4:
                return consumerTask;
            case 5:
                return clockTask;
            case 6:
                return activityTask;
            case 100:
                return visitTask;
            default:
                return null;
        }
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public OfficeSpaceTask getOfficeSpaceTask() {
        return officeSpaceTask;
    }

    public void setOfficeSpaceTask(OfficeSpaceTask officeSpaceTask) {
        this.officeSpaceTask = officeSpaceTask;
    }

    public ShareTask getShareTask() {
        return shareTask;
    }

    public void setShareTask(ShareTask shareTask) {
        this.shareTask = shareTask;
    }

    public StepTask getStepTask() {
        return stepTask;
    }

    public void setStepTask(StepTask stepTask) {
        this.stepTask = stepTask;
    }

    public ConsumerTask getConsumerTask() {
        return consumerTask;
    }

    public void setConsumerTask(ConsumerTask consumerTask) {
        this.consumerTask = consumerTask;
    }

    public ClockTask getClockTask() {
        return clockTask;
    }

    public void setClockTask(ClockTask clockTask) {
        this.clockTask = clockTask;
    }

    public ActivityTask getActivityTask() {
        return activityTask;
    }

    public void setActivityTask(ActivityTask activityTask) {
        this.activityTask = activityTask;
    }

    @Override
    public String validate() {
        if (begin == null || end == null) {
            return "开始结束时间不能为空";
        }
        if (taskType == null) {
            return "任务类型不能为空";
        }
        if (StrUtil.isEmpty(name)) {
            return "任务名称不能为空";
        }
        return getTask().validate();
    }
}
