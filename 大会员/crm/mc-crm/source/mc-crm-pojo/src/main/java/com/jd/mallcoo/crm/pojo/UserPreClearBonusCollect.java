package com.jd.mallcoo.crm.pojo;


import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 用户预清理积分计算报表
 * </p>
 *
 * @author zhangzhengping
 * @since 2021-05-28
 */
@TableName("user_pre_clear_bonus_collect")
public class UserPreClearBonusCollect implements Serializable {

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
     * 姓名
     */
    @TableField("user_name")
    private String userName;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 积分池剩余可用总积分
     */
    @TableField("bonus_pool_total_bonus")
    private BigDecimal bonusPoolTotalBonus;

    /**
     * 本商场剩余可用总积分
     */
    @TableField("project_total_bonus")
    private BigDecimal projectTotalBonus;

    /**
     * 积分池截止日期前要清零积分
     */
    @TableField("bonus_pool_clear_bonus")
    private BigDecimal bonusPoolClearBonus;

    /**
     * 本商场截止日期前要清零积分
     */
    @TableField("project_clear_bonus")
    private BigDecimal projectClearBonus;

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
     * 开卡来源项目 from project id
     */
    @TableField("source_project_id")
    private Long sourceProjectId;

    /**
     * 卡等级ID
     */
    @TableField("member_card_config_id")
    private Long memberCardConfigId;

    /**
     * 会员池Id
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 清零来源项目
     */
    @TableField("clear_source_project_ids")
    private String clearSourceProjectIds;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;


    public Long getSourceProjectId() {
        return sourceProjectId;
    }

    public void setSourceProjectId(Long sourceProjectId) {
        this.sourceProjectId = sourceProjectId;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getClearSourceProjectIds() {
        return clearSourceProjectIds;
    }

    public void setClearSourceProjectIds(String clearSourceProjectIds) {
        this.clearSourceProjectIds = clearSourceProjectIds;
    }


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

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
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

    public BigDecimal getBonusPoolTotalBonus() {
        return bonusPoolTotalBonus;
    }

    public void setBonusPoolTotalBonus(BigDecimal bonusPoolTotalBonus) {
        this.bonusPoolTotalBonus = bonusPoolTotalBonus;
    }

    public BigDecimal getProjectTotalBonus() {
        return projectTotalBonus;
    }

    public void setProjectTotalBonus(BigDecimal projectTotalBonus) {
        this.projectTotalBonus = projectTotalBonus;
    }

    public BigDecimal getBonusPoolClearBonus() {
        return bonusPoolClearBonus;
    }

    public void setBonusPoolClearBonus(BigDecimal bonusPoolClearBonus) {
        this.bonusPoolClearBonus = bonusPoolClearBonus;
    }

    public BigDecimal getProjectClearBonus() {
        return projectClearBonus;
    }

    public void setProjectClearBonus(BigDecimal projectClearBonus) {
        this.projectClearBonus = projectClearBonus;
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
        return "UserPreClearBonusCollect{" +
                "id=" + id +
                ", reportId=" + reportId +
                ", groupId=" + groupId +
                ", userName=" + userName +
                ", userId=" + userId +
                ", mobile=" + mobile +
                ", bonusPoolTotalBonus=" + bonusPoolTotalBonus +
                ", projectTotalBonus=" + projectTotalBonus +
                ", bonusPoolClearBonus=" + bonusPoolClearBonus +
                ", projectClearBonus=" + projectClearBonus +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", sourceProjectId=" + sourceProjectId +
                ", memberCardConfigId=" + memberCardConfigId +
                ", memberPoolId=" + memberPoolId +
                ", clearSourceProjectIds=" + clearSourceProjectIds +
                "}";
    }
}
