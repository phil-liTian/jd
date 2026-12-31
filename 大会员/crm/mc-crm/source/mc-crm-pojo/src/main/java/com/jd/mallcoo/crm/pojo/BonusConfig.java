package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分配置
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + bonus_pool_id
 */
@TableName("bonus_config")
public class BonusConfig implements Serializable {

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
     * 积分池ID
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 消费兑换积分有效期
     */
    @TableField("bonus_ex_deadline")
    private Integer bonusExDeadline;

    /**
     * 超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|
     */
    @TableField("bonus_limit_setting")
    private Integer bonusLimitSetting;

    /**
     * 积分下限开关，false:关，true:开。
     */
    @TableField("bonus_lower_limit_switch")
    private boolean bonusLowerLimitSwitch;

    /**
     * 积分下限值（小于等于0）
     */
    @TableField("bonus_lower_limit")
    private Long bonusLowerLimit;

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
     * 逻辑状态
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除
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
    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }
    public Integer getBonusExDeadline() {
        return bonusExDeadline;
    }

    public void setBonusExDeadline(Integer bonusExDeadline) {
        this.bonusExDeadline = bonusExDeadline;
    }
    public Integer getBonusLimitSetting() {
        return bonusLimitSetting;
    }

    public void setBonusLimitSetting(Integer bonusLimitSetting) {
        this.bonusLimitSetting = bonusLimitSetting;
    }

    public boolean isBonusLowerLimitSwitch() {
        return bonusLowerLimitSwitch;
    }

    public void setBonusLowerLimitSwitch(boolean bonusLowerLimitSwitch) {
        this.bonusLowerLimitSwitch = bonusLowerLimitSwitch;
    }

    public Long getBonusLowerLimit() {
        return bonusLowerLimit;
    }

    public void setBonusLowerLimit(Long bonusLowerLimit) {
        this.bonusLowerLimit = bonusLowerLimit;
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
        return "BonusConfig{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", bonusPoolId=" + bonusPoolId +
            ", bonusExDeadline=" + bonusExDeadline +
            ", bonusLimitSetting=" + bonusLimitSetting +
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
