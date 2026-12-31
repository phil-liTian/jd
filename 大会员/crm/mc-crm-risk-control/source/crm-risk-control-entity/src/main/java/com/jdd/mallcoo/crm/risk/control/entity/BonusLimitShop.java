package com.jdd.mallcoo.crm.risk.control.entity;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分上限（单商户）
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + project_id + biz_status
 */
@TableName("bonus_limit_shop")
public class BonusLimitShop implements Serializable {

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
     * 每天总上限（积分）
     */
    @TableField(value = "total_bonus_day", updateStrategy = FieldStrategy.IGNORED)
    private BigDecimal totalBonusDay;

    /**
     * 每天个人总上限（积分）
     */
    @TableField(value = "total_bonus_per_day", updateStrategy = FieldStrategy.IGNORED)
    private BigDecimal totalBonusPerDay;

    /**
     * 每天总上线（次数）
     */
    @TableField(value = "total_times_day", updateStrategy = FieldStrategy.IGNORED)
    private Integer totalTimesDay;

    /**
     * 每天个人总上线（次数）
     */
    @TableField(value = "total_times_per_day", updateStrategy = FieldStrategy.IGNORED)
    private Integer totalTimesPerDay;

    /**
     * 每月个人总上线（积分）
     */
    @TableField(value = "total_bonus_per_month", updateStrategy = FieldStrategy.IGNORED)
    private BigDecimal totalBonusPerMonth;

    /**
     * 每月个人总上线（次数）
     */
    @TableField(value = "total_times_per_month", updateStrategy = FieldStrategy.IGNORED)
    private Integer totalTimesPerMonth;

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

    public BigDecimal getTotalBonusDay() {
        return totalBonusDay;
    }

    public void setTotalBonusDay(BigDecimal totalBonusDay) {
        this.totalBonusDay = totalBonusDay;
    }

    public BigDecimal getTotalBonusPerDay() {
        return totalBonusPerDay;
    }

    public void setTotalBonusPerDay(BigDecimal totalBonusPerDay) {
        this.totalBonusPerDay = totalBonusPerDay;
    }

    public Integer getTotalTimesDay() {
        return totalTimesDay;
    }

    public void setTotalTimesDay(Integer totalTimesDay) {
        this.totalTimesDay = totalTimesDay;
    }

    public Integer getTotalTimesPerDay() {
        return totalTimesPerDay;
    }

    public void setTotalTimesPerDay(Integer totalTimesPerDay) {
        this.totalTimesPerDay = totalTimesPerDay;
    }

    public BigDecimal getTotalBonusPerMonth() {
        return totalBonusPerMonth;
    }

    public void setTotalBonusPerMonth(BigDecimal totalBonusPerMonth) {
        this.totalBonusPerMonth = totalBonusPerMonth;
    }

    public Integer getTotalTimesPerMonth() {
        return totalTimesPerMonth;
    }

    public void setTotalTimesPerMonth(Integer totalTimesPerMonth) {
        this.totalTimesPerMonth = totalTimesPerMonth;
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
        return "BonusLimitShop{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", totalBonusDay=" + totalBonusDay +
                ", totalBonusPerDay=" + totalBonusPerDay +
                ", totalTimesDay=" + totalTimesDay +
                ", totalTimesPerDay=" + totalTimesPerDay +
                ", totalBonusPerMonth=" + totalBonusPerMonth +
                ", totalTimesPerMonth=" + totalTimesPerMonth +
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
