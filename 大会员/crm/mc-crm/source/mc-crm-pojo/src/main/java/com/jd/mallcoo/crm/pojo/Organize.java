package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 集团
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：name
 *         biz_status
 */
@TableName("organize")
public class Organize implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 集团ID
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团名称
     */
    @TableField("name")
    private String name;

    /**
     * 业务池类型 0:未配置|1:会员积分池统一|2:会员积分池分开
     */
    @TableField("business_pool_type")
    private Integer businessPoolType;

    /**
     * 是否是多项目集团 0:否|1:是
     */
    @TableField("is_multi_project")
    private Integer isMultiProject;

    /**
     * 简介
     */
    @TableField("og_desc")
    private String ogDesc;

    /**
     * 是否空集团 0:否|1:是
     */
    @TableField("is_empty")
    private Integer isEmpty;

    /**
     * 集团CRM类型
     */
    @TableField("crm_type")
    private Integer crmType;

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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public Integer getIsMultiProject() {
        return isMultiProject;
    }

    public void setIsMultiProject(Integer isMultiProject) {
        this.isMultiProject = isMultiProject;
    }

    public String getOgDesc() {
        return ogDesc;
    }

    public void setOgDesc(String ogDesc) {
        this.ogDesc = ogDesc;
    }

    public Integer getIsEmpty() {
        return isEmpty;
    }

    public void setIsEmpty(Integer isEmpty) {
        this.isEmpty = isEmpty;
    }

    public Integer getCrmType() {
        return crmType;
    }

    public void setCrmType(Integer crmType) {
        this.crmType = crmType;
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
        return "Organize{" +
                "id=" + id +
                ", name=" + name +
                ", businessPoolType=" + businessPoolType +
                ", ogDesc=" + ogDesc +
                ", isEmpty=" + isEmpty +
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
