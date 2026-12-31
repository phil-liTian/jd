package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 用户商场基础可用总积分
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
@TableName("project_basic_total_bonus")
public class ProjectBasicTotalBonus implements Serializable {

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
     * 集团名称
     */
    @TableField("group_name")
    private String groupName;

    /**
     * 积分池ID from businesspool id
     */
    @TableField("business_pool_id")
    private Long businessPoolId;

    /**
     * 积分池名称
     */
    @TableField("business_pool_name")
    private String businessPoolName;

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
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 会员id from member id
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 剩余可用积分
     */
    @TableField("surplus_bonus")
    private BigDecimal surplusBonus;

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
    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }
    public Long getBusinessPoolId() {
        return businessPoolId;
    }

    public void setBusinessPoolId(Long businessPoolId) {
        this.businessPoolId = businessPoolId;
    }
    public String getBusinessPoolName() {
        return businessPoolName;
    }

    public void setBusinessPoolName(String businessPoolName) {
        this.businessPoolName = businessPoolName;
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
    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
    public BigDecimal getSurplusBonus() {
        return surplusBonus;
    }

    public void setSurplusBonus(BigDecimal surplusBonus) {
        this.surplusBonus = surplusBonus;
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
        return "ProjectBasicTotalBonus{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", groupName=" + groupName +
            ", businessPoolId=" + businessPoolId +
            ", businessPoolName=" + businessPoolName +
            ", projectId=" + projectId +
            ", projectName=" + projectName +
            ", userId=" + userId +
            ", memberId=" + memberId +
            ", cardNo=" + cardNo +
            ", mobile=" + mobile +
            ", surplusBonus=" + surplusBonus +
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
