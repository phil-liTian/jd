package com.jd.mallcoo.sms.center.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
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
    @ApiModelProperty(value = "创建人Id", required = true,name = "CreatorId")
    @JsonProperty("CreatorId")
    private Long creatorId;

    /**
     * 创建人
     */
    @NotNull
    @ApiModelProperty(value = "创建人", required = true,name = "Creator")
    @JsonProperty("Creator")
    private String creator;

    /**
     * 更新人Id
     */
    @NotNull
    @ApiModelProperty(value = "更新人Id", required = true,name="UpdaterId")
    @JsonProperty("UpdaterId")
    private Long updaterId;

    /**
     * 更新人
     */
    @NotNull
    @ApiModelProperty(value = "更新人", required = true,name="UpdaterId")
    @JsonProperty("Updater")
    private String updater;

    /**
     * 创建时间
     */
    @NotNull
    @ApiModelProperty(value = "创建时间", required = true,name="CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @NotNull
    @ApiModelProperty(value = "更新时间", required = true,name="UpdateTime")
    @JsonProperty("UpdateTime")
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

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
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
