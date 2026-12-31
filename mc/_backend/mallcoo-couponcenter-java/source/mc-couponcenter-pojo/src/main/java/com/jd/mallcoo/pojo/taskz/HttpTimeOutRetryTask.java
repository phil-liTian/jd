package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 券中心调用券渠道接口超时重试 任务
 */
@Document(collection = "HttpTimeOutRetryTask")
public class HttpTimeOutRetryTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 类别（1|发券超时）
     */
    @Field("Type")
    private int type;

    /**
     * 锁定数据（true：已锁定，false：未锁定）
     */
    @Field("Locked")
    private boolean locked;

    /**
     * 任务执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 任务是否结束
     */
    @Field("Finished")
    private boolean finished;

    /**
     * 请求入参（Json字符串）
     */
    @Field("Request")
    private String request;

    /**
     * 请求回参（Json字符串）
     */
    @Field("Response")
    private String response;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public boolean getLocked() {
        return locked;
    }

    public void setLocked(boolean locked) {
        this.locked = locked;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public boolean getFinished() {
        return finished;
    }

    public void setFinished(boolean finished) {
        this.finished = finished;
    }

    public String getRequest() {
        return request;
    }

    public void setRequest(String request) {
        this.request = request;
    }

    public String getResponse() {
        return response;
    }

    public void setResponse(String response) {
        this.response = response;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
