package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "JBTaskGet")
public class JBTaskGet extends BaseMallIdEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    /**
     * 任务类型
     */
    @Field("TaskType")
    private Integer taskType;
    /**
     * 任务领取时间
     */
    @Field("Begin")
    private LocalDateTime begin;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }
}
