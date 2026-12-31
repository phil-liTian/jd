package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分清零提醒
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 * 查询索引：group_id + bonus_pool_id + bcrtype
 */
@TableName("bonus_clear_remind_inform")
public class BonusClearRemindInform implements Serializable {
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
     * 类型 0:未配置|1:积分清零提醒|2:|积分清零通知
     */
    @TableField("bcrtype")
    private Integer bcrtype;

    /**
     * 是否开启通知 0:否|1:是
     */
    @TableField("is_open_remind")
    private Integer isOpenRemind;

    /**
     * 预提醒提前天数
     */
    @TableField("bonus_clear_day")
    private Integer bonusClearDay;

    /**
     * 发送时间
     */
    @TableField("send_msg_time")
    private LocalDateTime sendMsgTime;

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
     * 项目ID 积分池层的时候为0
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 是否本项目独立配置 0:否|1:是
     */
    @TableField("is_project_alone_setting")
    private Integer isProjectAloneSetting;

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
    public Integer getBcrtype() {
        return bcrtype;
    }

    public void setBcrtype(Integer bcrtype) {
        this.bcrtype = bcrtype;
    }
    public Integer getIsOpenRemind() {
        return isOpenRemind;
    }

    public void setIsOpenRemind(Integer isOpenRemind) {
        this.isOpenRemind = isOpenRemind;
    }
    public Integer getBonusClearDay() {
        return bonusClearDay;
    }

    public void setBonusClearDay(Integer bonusClearDay) {
        this.bonusClearDay = bonusClearDay;
    }
    public LocalDateTime getSendMsgTime() {
        return sendMsgTime;
    }

    public void setSendMsgTime(LocalDateTime sendMsgTime) {
        this.sendMsgTime = sendMsgTime;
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
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getIsProjectAloneSetting() {
        return isProjectAloneSetting;
    }

    public void setIsProjectAloneSetting(Integer isProjectAloneSetting) {
        this.isProjectAloneSetting = isProjectAloneSetting;
    }

    @Override
    public String toString() {
        return "BonusClearRemindInform{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", bcrtype=" + bcrtype +
                ", isOpenRemind=" + isOpenRemind +
                ", bonusClearDay=" + bonusClearDay +
                ", sendMsgTime=" + sendMsgTime +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", projectId=" + projectId +
                ", isProjectAloneSetting=" + isProjectAloneSetting +
                "}";
    }
}
