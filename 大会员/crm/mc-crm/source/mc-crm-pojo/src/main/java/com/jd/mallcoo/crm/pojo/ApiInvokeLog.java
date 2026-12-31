package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 任务调用日志
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
@TableName("api_invoke_log")
public class ApiInvokeLog implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID from project id
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 任务Id
     */
    @TableField("task_id")
    private Long taskId;

    /**
     * 调用类型 1:rpc 2:mq 3:rpc and mq
     */
    @TableField("invoke_type")
    private Integer invokeType;

    /**
     * 请求类型
     */
    @TableField("request_type")
    private Integer requestType;

    /**
     * 调用地址
     */
    @TableField("call_url")
    private String callUrl;

    /**
     * RabbitMq的exchangeName和routingKey配置，用逗号隔开
     */
    @TableField("rabbit_mq_config")
    private String rabbitMqConfig;

    /**
     * 请求参数
     */
    @TableField("call_request")
    private String callRequest;

    /**
     * 响应结果
     */
    @TableField("call_response")
    private String callResponse;

    /**
     * 调用开始时间
     */
    @TableField("start_time")
    private LocalDateTime startTime;

    /**
     * 调用结束时间
     */
    @TableField("end_time")
    private LocalDateTime endTime;

    /**
     * 调用时长
     */
    @TableField("duration")
    private Long duration;

    /**
     * 是否成功 0:否|1:是
     */
    @TableField("task_status")
    private Integer taskStatus;

    /**
     * 剩余的重试次数，大于0才重试
     */
    @TableField("retry_time")
    private Integer retryTime;

    /**
     * 最大重试次数
     */
    @TableField("max_retry_time")
    private Integer maxRetryTime;

    /**
     * 是否已经重试 0：否，1：是
     */
    @TableField("is_resend")
    private Integer isResend;

    /**
     * 下次重试的调用时间
     */
    @TableField("next_invoke_time")
    private LocalDateTime nextInvokeTime;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public Integer getInvokeType() {
        return invokeType;
    }

    public void setInvokeType(Integer invokeType) {
        this.invokeType = invokeType;
    }

    public Integer getRequestType() {
        return requestType;
    }

    public void setRequestType(Integer requestType) {
        this.requestType = requestType;
    }

    public String getCallUrl() {
        return callUrl;
    }

    public void setCallUrl(String callUrl) {
        this.callUrl = callUrl;
    }

    public String getRabbitMqConfig() {
        return rabbitMqConfig;
    }

    public void setRabbitMqConfig(String rabbitMqConfig) {
        this.rabbitMqConfig = rabbitMqConfig;
    }

    public String getCallRequest() {
        return callRequest;
    }

    public void setCallRequest(String callRequest) {
        this.callRequest = callRequest;
    }

    public String getCallResponse() {
        return callResponse;
    }

    public void setCallResponse(String callResponse) {
        this.callResponse = callResponse;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Long getDuration() {
        return duration;
    }

    public void setDuration(Long duration) {
        this.duration = duration;
    }

    public Integer getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(Integer taskStatus) {
        this.taskStatus = taskStatus;
    }

    public Integer getRetryTime() {
        return retryTime;
    }

    public void setRetryTime(Integer retryTime) {
        this.retryTime = retryTime;
    }

    public Integer getMaxRetryTime() {
        return maxRetryTime;
    }

    public void setMaxRetryTime(Integer maxRetryTime) {
        this.maxRetryTime = maxRetryTime;
    }

    public Integer getIsResend() {
        return isResend;
    }

    public void setIsResend(Integer isResend) {
        this.isResend = isResend;
    }

    public LocalDateTime getNextInvokeTime() {
        return nextInvokeTime;
    }

    public void setNextInvokeTime(LocalDateTime nextInvokeTime) {
        this.nextInvokeTime = nextInvokeTime;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    @Override
    public String toString() {
        return "ApiInvokeLog{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", taskId=" + taskId +
                ", invokeType=" + invokeType +
                ", callUrl=" + callUrl +
                ", rabbitMqConfig=" + rabbitMqConfig +
                ", callRequest=" + callRequest +
                ", callResponse=" + callResponse +
                ", startTime=" + startTime +
                ", endTime=" + endTime +
                ", duration=" + duration +
                ", taskStatus=" + taskStatus +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                "}";
    }
}