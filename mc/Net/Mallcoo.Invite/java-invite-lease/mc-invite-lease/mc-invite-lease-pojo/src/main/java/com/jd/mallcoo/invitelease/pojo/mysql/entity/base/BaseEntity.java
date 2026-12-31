package com.jd.mallcoo.invitelease.pojo.mysql.entity.base;

import com.baomidou.mybatisplus.annotation.FieldStrategy;
import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 实体通用类
 *
 * @author mallcoo
 */
public class BaseEntity implements Serializable {
    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 创建人Id
     */
    @TableField(value = "creater_id")
    private Long creatorId;

    /**
     * 创建人名称
     */
    @TableField(value = "creater")
    private String creator;

    /**
     * 更新人Id
     */
    @TableField(value = "updater_id")
    private Long updatorId;

    /**
     * 更新人名称
     */
    @TableField(value = "updater")
    private String updator;

    /**
     * 创建时间
     */
    @TableField(value = "create_time")
    private LocalDateTime createTime;

    /**
     * 更新时间。注意：在建表时，update_time需要设置默认值为 CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3)，才会在每次更新实体时自动更新
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 数据状态，对应BizStatusEnum枚举
     */
    @TableField(value = "biz_status")
    private Integer bizStatus;

    /**
     * 数据迁移备注
     */
    private String sysModRemark;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(Long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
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

    public String getSysModRemark() {
        return sysModRemark;
    }

    public void setSysModRemark(String sysModRemark) {
        this.sysModRemark = sysModRemark;
    }
}
