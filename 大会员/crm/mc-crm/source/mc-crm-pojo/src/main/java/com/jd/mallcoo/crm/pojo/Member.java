package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 会员表
 * </p>
 *
 * @author zzc
 * @since 2020-09-12
 * 查询索引：group_id + mobile
 *         group_id + member_pool_id + mobile + card_no
 *         member_pool_id + mobile
 *         user_id
 */
@TableName("member")
public class Member implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 会员ID
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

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
     * 项目ID from project id
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 数据来源 from datadic biz_enum_value
     */
    @TableField("datasource")
    private Long datasource;

    /**
     * 业务ID
     */
    @TableField("business_source_id")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @TableField("business_source_data")
    private String businessSourceData;

    /**
     * 来源系统 from datadic biz_enum_value
     */
    @TableField("origin_system")
    private Long originSystem;

    /**
     * 卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 卡等级ID
     */
    @TableField("member_card_config_id")
    private Long memberCardConfigId;

    /**
     * 卡等级名称
     */
    @TableField("title")
    private String title;

    /**
     * 卡级level
     */
    @TableField("card_level")
    private Integer cardLevel;

    /**
     * 注销时间
     */
    @TableField("login_off_time")
    private LocalDateTime loginOffTime;

    /**
     * 是否已注销 0:否,1:是
     */
    @TableField("is_login_off")
    private Integer isLoginOff;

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
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    /**
     * 逻辑Id
     */
    @TableField("logic_id")
    private Long logicId;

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
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public Long getDatasource() {
        return datasource;
    }

    public void setDatasource(Long datasource) {
        this.datasource = datasource;
    }
    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }
    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }
    public Long getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Long originSystem) {
        this.originSystem = originSystem;
    }
    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }
    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }
    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public LocalDateTime getLoginOffTime() {
        return loginOffTime;
    }

    public void setLoginOffTime(LocalDateTime loginOffTime) {
        this.loginOffTime = loginOffTime;
    }

    public Integer getIsLoginOff() {
        return isLoginOff;
    }

    public void setIsLoginOff(Integer isLoginOff) {
        this.isLoginOff = isLoginOff;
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

    public Long getLogicId() {
        return logicId;
    }

    public void setLogicId(Long logicId) {
        this.logicId = logicId;
    }

    @Override
    public String toString() {
        return "Member{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", memberPoolId=" + memberPoolId +
            ", userId=" + userId +
            ", mobile=" + mobile +
            ", projectId=" + projectId +
            ", datasource=" + datasource +
            ", businessSourceId=" + businessSourceId +
            ", businessSourceData=" + businessSourceData +
            ", originSystem=" + originSystem +
            ", cardNo=" + cardNo +
            ", memberCardConfigId=" + memberCardConfigId +
            ", title=" + title +
            ", cardLevel=" + cardLevel +
            ", loginOffTime=" + loginOffTime +
            ", isLoginOff=" + isLoginOff +
            ", createrId=" + createrId +
            ", creater=" + creater +
            ", createTime=" + createTime +
            ", updaterId=" + updaterId +
            ", updater=" + updater +
            ", updateTime=" + updateTime +
            ", bizStatus=" + bizStatus +
            ", isDelete=" + isDelete +
            ", logicId=" + logicId +
        "}";
    }
}
