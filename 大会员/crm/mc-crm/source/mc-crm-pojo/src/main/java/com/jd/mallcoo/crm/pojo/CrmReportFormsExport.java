package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分订单化导出任务表
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 * 查询索引：group_id + biz_status
 */
@TableName("crm_report_forms_export")
public class CrmReportFormsExport implements Serializable {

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
     * 文件地址
     */
    @TableField("filepath")
    private String filepath;

    /**
     * 生成类型 1代表积分对账单，2代表即将清零积分预结算-按标准清零时间统计，3代表即将清零积分预结算-统计某个时间前过期的积分，4代表用户积分清零预计算报表
     */
    @TableField("creater_type")
    private Integer createrType;

    /**
     * 生成状态 0代表待生成，1代表生成中，2代表已生成，-1代表生成失败
     */
    @TableField("creater_status")
    private Integer createrStatus;

    /**
     * 开始时间
     */
    @TableField("begin_time")
    private LocalDateTime beginTime;

    /**
     * 结束时间
     */
    @TableField("end_time")
    private LocalDateTime endTime;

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
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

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

    public String getFilepath() {
        return filepath;
    }

    public void setFilepath(String filepath) {
        this.filepath = filepath;
    }

    public Integer getCreaterType() {
        return createrType;
    }

    public void setCreaterType(Integer createrType) {
        this.createrType = createrType;
    }

    public Integer getCreaterStatus() {
        return createrStatus;
    }

    public void setCreaterStatus(Integer createrStatus) {
        this.createrStatus = createrStatus;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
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
        return "CrmReportFormsExport{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", filepath=" + filepath +
                ", createrType=" + createrType +
                ", createrStatus=" + createrStatus +
                ", beginTime=" + beginTime +
                ", endTime=" + endTime +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", projectId=" + projectId +
                ", memberPoolId=" + memberPoolId +
                "}";
    }
}
