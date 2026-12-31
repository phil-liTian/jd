package com.jd.mallcoo.custom.mp.contract.base;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * API返回基类，包含通用字段。
 *
 * @author mallcoo
 */
public class BaseDto implements Serializable {
    /**
     * ID
     */
    @NotNull
    @ApiModelProperty(value = "ID", required = true)
    @ExcelIgnore
    private Long id;

    /**
     * 创建人Id
     */
    @NotNull
    @ApiModelProperty(value = "创建人Id", required = true)
    @ExcelIgnore
    private Long creatorId;

    /**
     * 创建人
     */
    @NotNull
    @ApiModelProperty(value = "创建人", required = true)
    @ExcelIgnore
    private String creator;

    /**
     * 更新人Id
     */
    @NotNull
    @ApiModelProperty(value = "更新人Id", required = true)
    @ExcelIgnore
    private Long updatorId;

    /**
     * 更新人
     */
    @NotNull
    @ApiModelProperty(value = "更新人", required = true)
    @ExcelIgnore
    private String updator;

    /**
     * 创建时间
     */
    @NotNull
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    @ExcelIgnore
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @NotNull
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "更新时间", required = true)
    @ExcelIgnore
    private LocalDateTime updateTime;


    /**
     * 是否删除
     */
    @NotNull
    @ApiModelProperty(value = "是否删除", required = true)
    @ExcelIgnore
    private Boolean isDel;
    /**
     * 数据状态 1：正常 2:冻结 3:删除
     */
    @ExcelIgnore
    private int bizStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Boolean getIsDel() {
        return isDel;
    }

    public void setIsDel(Boolean del) {
        isDel = del;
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

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }
}
