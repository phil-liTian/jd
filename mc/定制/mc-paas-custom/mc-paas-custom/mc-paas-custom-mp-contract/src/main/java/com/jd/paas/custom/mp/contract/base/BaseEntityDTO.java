package com.jd.paas.custom.mp.contract.base;

import com.alibaba.excel.annotation.ExcelIgnore;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 基础DTO类，字段类型与BaseEntity保持一致，用于ModelMapper映射
 *
 * @author mallcoo
 */
public class BaseEntityDTO {

    /**
     * 主键
     */
    @ApiModelProperty(value = "id编号")
    @ExcelIgnore
    private long id;

    /**
     * 创建人Id
     */
    @ApiModelProperty(value = "创建人Id")
    @ExcelIgnore
    private long creatorId;

    /**
     * 创建人
     */
    @ApiModelProperty(value = "创建人")
    @ExcelIgnore
    private String creator;

    /**
     * 更新人Id
     */
    @ApiModelProperty(value = "更新人Id")
    @ExcelIgnore
    private long updatorId;

    /**
     * 更新人
     */
    @ApiModelProperty(value = "更新人")
    @ExcelIgnore
    private String updator;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间")
    @ExcelIgnore
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间")
    @ExcelIgnore
    private LocalDateTime updateTime;

    /**
     * 数据状态 1:正常 2:冻结 3:删除
     */
    @ApiModelProperty(value = "数据状态")
    @ExcelIgnore
    private int bizStatus;

    /**
     * 是否删除
     */
    @ApiModelProperty(value = "是否删除")
    @ExcelIgnore
    private Boolean isDel;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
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

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Boolean getDel() {
        return isDel;
    }

    public void setDel(Boolean del) {
        isDel = del;
    }
}