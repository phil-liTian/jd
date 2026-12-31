package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 用户
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + mobile
 *         mobile
 */
@TableName("user")
public class User implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField(value = "group_id", updateStrategy = FieldStrategy.DEFAULT)
    private Long groupId;

    /**
     * 项目
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 昵称
     */
    @TableField("nick_name")
    private String nickName;

    /**
     * 头像
     */
    @TableField("avatar")
    private String avatar;

    /**
     * 黑白名单
     */
    @TableField("black_or_white")
    private Integer blackOrWhite;

    /**
     * 数据来源 from datadic biz_enum_value
     */
    @TableField("data_source")
    private Long dataSource;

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

    /**
     * 外部编号
     */
    @TableField("ref_id")
    private String refId;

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
    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }
    public Integer getBlackOrWhite() {
        return blackOrWhite;
    }

    public void setBlackOrWhite(Integer blackOrWhite) {
        this.blackOrWhite = blackOrWhite;
    }
    public Long getDataSource() {
        return dataSource;
    }

    public void setDataSource(Long dataSource) {
        this.dataSource = dataSource;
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

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    @Override
    public String toString() {
        return "User{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", projectId=" + projectId +
            ", mobile=" + mobile +
            ", nickName=" + nickName +
            ", avatar=" + avatar +
            ", blackOrWhite=" + blackOrWhite +
            ", dataSource=" + dataSource +
            ", businessSourceId=" + businessSourceId +
            ", businessSourceData=" + businessSourceData +
            ", originSystem=" + originSystem +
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
            ", refId=" + refId +
        "}";
    }
}
