package com.jd.mallcoo.sms.center.service.contract.base;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * API返回基类，包含通用字段。
 *
 * @author mallcoo
 */
public class BaseDTO {
    /**
     * 创建人Id
     */
    @NotNull
    @ApiModelProperty(value = "创建人Id", required = true)
    private Long creatorId;

    /**
     * 创建人
     */
    @NotNull
    @ApiModelProperty(value = "创建人", required = true)
    private String creator;

    /**
     * 更新人Id
     */
    @NotNull
    @ApiModelProperty(value = "更新人Id", required = true)
    private Long updatorId;

    /**
     * 更新人
     */
    @NotNull
    @ApiModelProperty(value = "更新人", required = true)
    private String updator;

    /**
     * 创建时间
     */
    @NotNull
    @ApiModelProperty(value = "创建时间", required = true)
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @NotNull
    @ApiModelProperty(value = "更新时间", required = true)
    private LocalDateTime updateTime;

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
}
