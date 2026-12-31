package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "UserTaskRecord")
@AutoRepository
public class UserTaskRecord extends BusinessLongEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;
    @Field("CardNo")
    private String cardNo;
    /**
     * 任务id
     */
    @Field("TaskId")
    private Long taskId;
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
     * 任务名称
     */
    @Field("TaskName")
    private String taskName;
    /**
     * 状态值
     * 0：未开始
     * 1：进行中
     * 2：已完成
     */
    @Field("Status")
    private Integer status;
    /**
     * 完成时间
     */
    @Field("CompletionTime")
    private LocalDateTime completionTime;

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCompletionTime() {
        return completionTime;
    }

    public void setCompletionTime(LocalDateTime completionTime) {
        this.completionTime = completionTime;
    }
}
