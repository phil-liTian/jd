package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分对账单统计 
 * </p>
 *
 * @author zzc
 * @since 2021-01-13
 */
@TableName("bonus_statement_collect")
public class BonusStatementCollect implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 导出报表ID
     */
    @TableField("report_id")
    private Long reportId;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 积分使用项目ID
     */
    @TableField("point_used_project_id")
    private Long pointUsedProjectId;

    /**
     * 积分使用项目名称
     */
    @TableField("point_used_project_name")
    private String pointUsedProjectName;

    /**
     * 积分获得项目ID
     */
    @TableField("point_origin_project_id")
    private Long pointOriginProjectId;

    /**
     * 积分获得项目名称
     */
    @TableField("point_origin_project_name")
    private String pointOriginProjectName;

    /**
     * 本期使用的积分
     */
    @TableField("bonus")
    private BigDecimal bonus;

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
    public Long getReportId() {
        return reportId;
    }

    public void setReportId(Long reportId) {
        this.reportId = reportId;
    }
    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }
    public Long getPointUsedProjectId() {
        return pointUsedProjectId;
    }

    public void setPointUsedProjectId(Long pointUsedProjectId) {
        this.pointUsedProjectId = pointUsedProjectId;
    }
    public String getPointUsedProjectName() {
        return pointUsedProjectName;
    }

    public void setPointUsedProjectName(String pointUsedProjectName) {
        this.pointUsedProjectName = pointUsedProjectName;
    }
    public Long getPointOriginProjectId() {
        return pointOriginProjectId;
    }

    public void setPointOriginProjectId(Long pointOriginProjectId) {
        this.pointOriginProjectId = pointOriginProjectId;
    }
    public String getPointOriginProjectName() {
        return pointOriginProjectName;
    }

    public void setPointOriginProjectName(String pointOriginProjectName) {
        this.pointOriginProjectName = pointOriginProjectName;
    }
    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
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
        return "BonusStatementCollect{" +
            "id=" + id +
            ", reportId=" + reportId +
            ", groupId=" + groupId +
            ", pointUsedProjectId=" + pointUsedProjectId +
            ", pointUsedProjectName=" + pointUsedProjectName +
            ", pointOriginProjectId=" + pointOriginProjectId +
            ", pointOriginProjectName=" + pointOriginProjectName +
            ", bonus=" + bonus +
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
