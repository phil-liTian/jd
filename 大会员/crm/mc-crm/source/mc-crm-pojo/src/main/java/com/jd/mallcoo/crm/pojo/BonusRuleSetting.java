package com.jd.mallcoo.crm.pojo;

import java.math.BigDecimal;
import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import java.time.LocalDateTime;
import java.io.Serializable;

/**
 * <p>
 * 商场消费积分活动规则配置
 * </p>
 *
 * @author zzc
 * @since 2020-09-01
 * 查询索引：group_id + project_id + biz_status
 */
public class BonusRuleSetting implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 积分池ID
     */
    private Long bonusPoolId;

    /**
     * 项目ID
     */
    private Long projectId;

    /**
     * 额外赠送最大积分值 0:否|1:是
     */
    private BigDecimal extraMaxBonus;

    /**
     * 最大倍数
     */
    private Integer maxMultple;

    /**
     * 创建人ID
     */
    private Long createrId;

    /**
     * 创建人
     */
    private String creater;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    private Long updaterId;

    /**
     * 更新人
     */
    private String updater;

    /**
     * 更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    private Integer isDelete;

    /**
     * 活动规则版本，1：代表老规则，2：代表新规则
     */
    @TableField("activity_rules_version")
    private Integer activityRulesVersion;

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
    public BigDecimal getExtraMaxBonus() {
        return extraMaxBonus;
    }

    public void setExtraMaxBonus(BigDecimal extraMaxBonus) {
        this.extraMaxBonus = extraMaxBonus;
    }
    public Integer getMaxMultple() {
        return maxMultple;
    }

    public void setMaxMultple(Integer maxMultple) {
        this.maxMultple = maxMultple;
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

    public Integer getActivityRulesVersion() {
        return activityRulesVersion;
    }

    public void setActivityRulesVersion(Integer activityRulesVersion) {
        this.activityRulesVersion = activityRulesVersion;
    }

    @Override
    public String toString() {
        return "MallBonusRuleSetting{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", bonusPoolId=" + bonusPoolId +
            ", projectId=" + projectId +
            ", extraMaxBonus=" + extraMaxBonus +
            ", maxMultple=" + maxMultple +
            ", createrId=" + createrId +
            ", creater=" + creater +
            ", createTime=" + createTime +
            ", updaterId=" + updaterId +
            ", updater=" + updater +
            ", updateTime=" + updateTime +
            ", bizStatus=" + bizStatus +
            ", isDelete=" + isDelete +
            ", activityRulesVersion=" + activityRulesVersion +
        "}";
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }
}
