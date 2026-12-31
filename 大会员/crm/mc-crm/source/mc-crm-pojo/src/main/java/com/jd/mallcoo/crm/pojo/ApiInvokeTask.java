package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 调用Api task
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
@TableName("api_invoke_task")
public class ApiInvokeTask implements Serializable {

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
     * 剩余重试次数
     */
    @TableField("retry_time")
    private Integer retryTime;

    /**
     * 最大重试次数
     */
    @TableField("max_retry_time")
    private Integer maxRetryTime;

    /**
     * 事件请求类型
     */
    @TableField("request_type")
    private Integer requestType;

    /**
     * 任务状态 0:未运行|1:运行中|2:运行成功|3:运行失败
     */
    @TableField("task_status")
    private Integer taskStatus;

    /**
     * 请求Url地址
     */
    @TableField("api_url")
    private String apiUrl;

    /**
     * RabbitMq的exchangeName和routingKey配置，用逗号隔开
     */
    @TableField("rabbit_mq_config")
    private String rabbitMqConfig;

    /**
     * 调用时间
     */
    @TableField("invoke_time")
    private LocalDateTime invokeTime;

    /**
     * 调用类型 1:rpc 2:mq 3:rpc and mq
     */
    @TableField("call_type")
    private Integer callType;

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
     * 上一次失败的任务ID
     */
    @TableField("last_task_id")
    private Long lastTaskId;

    /**
     * 备注
     */
    @TableField("biz_remark")
    private String bizRemark;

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

    /**
     * 乐观锁
     */
    @TableField("task_version")
    private Integer taskVersion;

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

    public Integer getRequestType() {
        return requestType;
    }

    public void setRequestType(Integer requestType) {
        this.requestType = requestType;
    }

    public Integer getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(Integer taskStatus) {
        this.taskStatus = taskStatus;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getRabbitMqConfig() {
        return rabbitMqConfig;
    }

    public void setRabbitMqConfig(String rabbitMqConfig) {
        this.rabbitMqConfig = rabbitMqConfig;
    }

    public LocalDateTime getInvokeTime() {
        return invokeTime;
    }

    public void setInvokeTime(LocalDateTime invokeTime) {
        this.invokeTime = invokeTime;
    }

    public Integer getCallType() {
        return callType;
    }

    public void setCallType(Integer callType) {
        this.callType = callType;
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

    public Long getLastTaskId() {
        return lastTaskId;
    }

    public void setLastTaskId(Long lastTaskId) {
        this.lastTaskId = lastTaskId;
    }

    public String getBizRemark() {
        return bizRemark;
    }

    public void setBizRemark(String bizRemark) {
        this.bizRemark = bizRemark;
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

    public Integer getTaskVersion() {
        return taskVersion;
    }

    public void setTaskVersion(Integer taskVersion) {
        this.taskVersion = taskVersion;
    }

    @Override
    public String toString() {
        return "ApiInvokeTask{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", retryTime=" + retryTime +
                ", requestType=" + requestType +
                ", taskStatus=" + taskStatus +
                ", apiUrl=" + apiUrl +
                ", rabbitMqConfig=" + rabbitMqConfig +
                ", invokeTime=" + invokeTime +
                ", callType=" + callType +
                ", callRequest=" + callRequest +
                ", callResponse=" + callResponse +
                ", lastTaskId=" + lastTaskId +
                ", bizRemark=" + bizRemark +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", taskVersion=" + taskVersion +
                "}";
    }
}