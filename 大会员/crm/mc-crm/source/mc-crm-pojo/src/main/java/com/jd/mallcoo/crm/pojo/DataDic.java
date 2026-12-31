package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 数据字典
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
@TableName("data_dic")
public class DataDic implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 业务类型
     */
    @TableField("biz_type")
    private Integer bizType;

    /**
     * 业务名称
     */
    @TableField("biz_name")
    private String bizName;

    /**
     * 业务枚举名称
     */
    @TableField("biz_enum_name")
    private String bizEnumName;

    /**
     * 业务枚举值
     */
    @TableField("biz_enum_value")
    private String bizEnumValue;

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
    public Integer getBizType() {
        return bizType;
    }

    public void setBizType(Integer bizType) {
        this.bizType = bizType;
    }
    public String getBizName() {
        return bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }
    public String getBizEnumName() {
        return bizEnumName;
    }

    public void setBizEnumName(String bizEnumName) {
        this.bizEnumName = bizEnumName;
    }
    public String getBizEnumValue() {
        return bizEnumValue;
    }

    public void setBizEnumValue(String bizEnumValue) {
        this.bizEnumValue = bizEnumValue;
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
        return "DataDic{" +
            "id=" + id +
            ", bizType=" + bizType +
            ", bizName=" + bizName +
            ", bizEnumName=" + bizEnumName +
            ", bizEnumValue=" + bizEnumValue +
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
