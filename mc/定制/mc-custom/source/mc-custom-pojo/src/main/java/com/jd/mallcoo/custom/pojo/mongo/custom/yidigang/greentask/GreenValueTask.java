package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.*;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "GreenValueTask")
@AutoRepository
public class GreenValueTask extends BusinessLongEntity {
    /**
     * 任务开始时间
     */
    @Field("Begin")
    private LocalDateTime begin;
    /**
     * 任务结束时间
     */
    @Field("End")
    private LocalDateTime end;
    /**
     * 任务名称
     */
    @Field("Name")
    private String name;
    /**
     * 1:写字楼认证
     * 2:助力分享
     * 3:绿色步数
     * 4:绿色消费
     * 5:打卡任务
     * 6:报名活动
     */
    @Field("TaskType")
    private Integer taskType;
    /**
     * 写字楼认证任务
     */
    @Field("OfficeSpaceTask")
    private OfficeSpaceTask officeSpaceTask;
    /**
     * 助力分享
     */
    @Field("ShareTask")
    private ShareTask shareTask;
    /**
     * 绿色步数
     */
    @Field("StepTask")
    private StepTask stepTask;
    /**
     * 绿色消费
     */
    @Field("ConsumerTask")
    private ConsumerTask consumerTask;
    /**
     * 打卡任务
     */
    @Field("ClockTask")
    private ClockTask clockTask;
    /**
     * 活动报名
     */
    @Field("ActivityTask")
    private ActivityTask activityTask;

    /**
     * 访问任务
     */
    @Field("VisitTask")
    private VisitTask visitTask;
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

    public VisitTask getVisitTask() {
        return visitTask;
    }

    public void setVisitTask(VisitTask visitTask) {
        this.visitTask = visitTask;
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
}
