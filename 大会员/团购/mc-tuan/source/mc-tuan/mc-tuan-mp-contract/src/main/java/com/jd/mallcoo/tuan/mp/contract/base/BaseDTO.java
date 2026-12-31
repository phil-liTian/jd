package com.jd.mallcoo.tuan.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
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
    @Schema(description = "创建人Id", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("CreatorId")
    private Long creatorId;

    /**
     * 创建人
     */
    @NotNull
    @Schema(description = "创建人", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("Creator")
    private String creator;

    /**
     * 更新人Id
     */
    @NotNull
    @Schema(description = "更新人Id", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("UpdatorId")
    private Long updatorId;

    /**
     * 更新人
     */
    @NotNull
    @Schema(description = "更新人", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("Updator")
    private String updator;

    /**
     * 创建时间
     */
    @NotNull
    @Schema(description = "创建时间", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @NotNull
    @Schema(description = "更新时间", requiredMode = Schema.RequiredMode.REQUIRED)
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
