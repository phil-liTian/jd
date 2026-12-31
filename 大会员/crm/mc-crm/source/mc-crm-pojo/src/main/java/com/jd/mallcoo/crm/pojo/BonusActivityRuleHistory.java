package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.pojo.typehandles.BonusActivityRuleInfoTypeHandler;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 消费活动积分规则匹配log
 * </p>
 *
 * @author zzc
 * @since 2020-09-24
 */
@TableName(value = "bonus_activity_rule_history",autoResultMap = true)
public class BonusActivityRuleHistory implements Serializable {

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
     * 积分池ID from businesspool id
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 外部单据号,积分操作关联业务唯一ID
     */
    @TableField("ref_id")
    private String refId;

    /**
     * 获得积分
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

    public static long getSerialVersionUID() {
        return serialVersionUID;
    }

    public List<BonusActivityRuleInfo> getBonusActivityRuleInfoList() {
        return bonusActivityRuleInfoList;
    }

    public void setBonusActivityRuleInfoList(List<BonusActivityRuleInfo> bonusActivityRuleInfoList) {
        this.bonusActivityRuleInfoList = bonusActivityRuleInfoList;
    }

    /**
     * 消费活动规则
     */
    @TableField(value = "bonus_activity_rule_Info_list",typeHandler = BonusActivityRuleInfoTypeHandler.class)

    private List<BonusActivityRuleInfo> bonusActivityRuleInfoList;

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
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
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
        return "BonusActivityRuleHistory{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", bonusPoolId=" + bonusPoolId +
            ", projectId=" + projectId +
            ", userId=" + userId +
            ", refId=" + refId +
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
