package com.jdd.mallcoo.crm.risk.control.entity;

import com.baomidou.mybatisplus.annotation.*;
import com.jdd.mallcoo.crm.risk.control.entity.json.RiskConsume;
import com.jdd.mallcoo.crm.risk.control.entity.typehandler.RiskConsumeTypeHandler;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 异常用户审核历史
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
@TableName("risk_user_audit_history")
public class RiskUserAuditHistory implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 项目名称
     */
    @TableField("project_name")
    private String projectName;

    /**
     * 用户ID
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他
     */
    @TableField("risk_type")
    private Integer riskType;

    /**
     * 标记时间
     */
    @TableField("risk_time")
    private LocalDateTime riskTime;

    /**
     * 标记原因
     */
    @TableField("risk_reason")
    private String riskReason;

    /**
     * 异常行为信息
     */
    @TableField(value = "risk_consume_list", typeHandler = RiskConsumeTypeHandler.class)
    private List<RiskConsume> riskConsumeList;

    /**
     * 处理状态 0：未设置，1：待处理，2：已处理
     */
    @TableField("process_status")
    private Integer processStatus;

    /**
     * 处理结果 0：未设置，1：暂不处置，2：标记为白名单，3：标记为黑名单
     */
    @TableField("process_result")
    private Integer processResult;

    /**
     * 处理人ID
     */
    @TableField("processor_id")
    private Long processorId;

    /**
     * 处理人
     */
    @TableField("processor")
    private String processor;

    /**
     * 处理时间
     */
    @TableField("process_time")
    private LocalDateTime processTime;

    /**
     * 处理备注
     */
    @TableField("process_remark")
    private String processRemark;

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

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getRiskType() {
        return riskType;
    }

    public void setRiskType(Integer riskType) {
        this.riskType = riskType;
    }

    public LocalDateTime getRiskTime() {
        return riskTime;
    }

    public void setRiskTime(LocalDateTime riskTime) {
        this.riskTime = riskTime;
    }

    public String getRiskReason() {
        return riskReason;
    }

    public void setRiskReason(String riskReason) {
        this.riskReason = riskReason;
    }

    public List<RiskConsume> getRiskConsumeList() {
        return riskConsumeList;
    }

    public void setRiskConsumeList(List<RiskConsume> riskConsumeList) {
        this.riskConsumeList = riskConsumeList;
    }

    public Integer getProcessStatus() {
        return processStatus;
    }

    public void setProcessStatus(Integer processStatus) {
        this.processStatus = processStatus;
    }

    public Integer getProcessResult() {
        return processResult;
    }

    public void setProcessResult(Integer processResult) {
        this.processResult = processResult;
    }

    public Long getProcessorId() {
        return processorId;
    }

    public void setProcessorId(Long processorId) {
        this.processorId = processorId;
    }

    public String getProcessor() {
        return processor;
    }

    public void setProcessor(String processor) {
        this.processor = processor;
    }

    public LocalDateTime getProcessTime() {
        return processTime;
    }

    public void setProcessTime(LocalDateTime processTime) {
        this.processTime = processTime;
    }

    public String getProcessRemark() {
        return processRemark;
    }

    public void setProcessRemark(String processRemark) {
        this.processRemark = processRemark;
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
        return "RiskUserAuditHistory{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", projectName=" + projectName +
                ", userId=" + userId +
                ", mobile=" + mobile +
                ", riskType=" + riskType +
                ", riskTime=" + riskTime +
                ", riskReason=" + riskReason +
                ", processStatus=" + processStatus +
                ", processResult=" + processResult +
                ", processorId=" + processorId +
                ", processor=" + processor +
                ", processTime=" + processTime +
                ", processRemark=" + processRemark +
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
