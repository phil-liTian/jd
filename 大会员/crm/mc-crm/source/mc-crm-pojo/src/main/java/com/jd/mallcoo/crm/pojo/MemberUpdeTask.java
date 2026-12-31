package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.enums.BizStatusEnum;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 升降级任务表
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
@TableName("member_upde_task")
public class MemberUpdeTask implements Serializable {
    public MemberUpdeTask() {
        this.setUpdateTime(LocalDateTime.now());
        this.setUpdateTime(LocalDateTime.now());
        this.setBizStatus(BizStatusEnum.NORMAL.getCode());
        this.setIsDelete(0);
    }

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
     * 会员池ID from business id
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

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
     * 消费积分ID
     */
    @TableField("consume_bonus_id")
    private Long consumeBonusId;

    /**
     * 类型 0:未配置|1:正常升降级|2:退货退积分重算|
     */
    @TableField("upde_task_type")
    private Integer updeTaskType;

    /**
     * 升级执行状态 0:不存在|1:处理中|2:成功|3:失败|
     */
    @TableField("sync_state")
    private Integer syncState;

    /**
     * 执行次数
     */
    @TableField("run_number")
    private Integer runNumber;

    /**
     * 提示消息
     */
    @TableField("err_message")
    private String errMessage;

    /**
     * 订单时间
     */
    @TableField("order_time")
    private LocalDateTime orderTime;

    /**
     * 计算时间
     */
    @TableField("calculate_time")
    private LocalDateTime calculateTime;

    /**
     * 是否降级重算 0:否|1:是
     */
    @TableField("is_upde_retry")
    private Boolean isUpdeRetry;

    /**
     * 是否超上限 0:否|1:是
     */
    @TableField("is_up_limit")
    private Boolean isUpLimit;

    /**
     * 积分动作
     */
    @TableField("bonus_action")
    private Integer bonusAction;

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
     * (积分表)外部单号
     */
    @TableField("refid")
    private String refid;

    public String getRefid() {
        return refid;
    }

    public void setRefid(String refid) {
        this.refid = refid;
    }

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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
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

    public Long getConsumeBonusId() {
        return consumeBonusId;
    }

    public void setConsumeBonusId(Long consumeBonusId) {
        this.consumeBonusId = consumeBonusId;
    }

    public Integer getUpdeTaskType() {
        return updeTaskType;
    }

    public void setUpdeTaskType(Integer updeTaskType) {
        this.updeTaskType = updeTaskType;
    }

    public Integer getSyncState() {
        return syncState;
    }

    public void setSyncState(Integer syncState) {
        this.syncState = syncState;
    }

    public Integer getRunNumber() {
        return runNumber;
    }

    public void setRunNumber(Integer runNumber) {
        this.runNumber = runNumber;
    }

    public String getErrMessage() {
        return errMessage;
    }

    public void setErrMessage(String errMessage) {
        this.errMessage = errMessage;
    }

    public LocalDateTime getOrderTime() {
        return orderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        this.orderTime = orderTime;
    }

    public LocalDateTime getCalculateTime() {
        return calculateTime;
    }

    public void setCalculateTime(LocalDateTime calculateTime) {
        this.calculateTime = calculateTime;
    }

    public Boolean getIsUpdeRetry() {
        return isUpdeRetry;
    }

    public void setIsUpdeRetry(Boolean isUpdeRetry) {
        this.isUpdeRetry = isUpdeRetry;
    }

    public Boolean getIsUpLimit() {
        return isUpLimit;
    }

    public void setIsUpLimit(Boolean isUpLimit) {
        this.isUpLimit = isUpLimit;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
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
        return "MemberUpdeTask{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", memberPoolId=" + memberPoolId +
                ", projectId=" + projectId +
                ", userId=" + userId +
                ", consumeBonusId=" + consumeBonusId +
                ", updeTaskType=" + updeTaskType +
                ", syncState=" + syncState +
                ", runNumber=" + runNumber +
                ", errMessage=" + errMessage +
                ", orderTime=" + orderTime +
                ", calculateTime=" + calculateTime +
                ", isUpdeRetry=" + isUpdeRetry +
                ", isUpLimit=" + isUpLimit +
                ", bonusAction=" + bonusAction +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", refid=" + refid +
                "}";
    }
}
