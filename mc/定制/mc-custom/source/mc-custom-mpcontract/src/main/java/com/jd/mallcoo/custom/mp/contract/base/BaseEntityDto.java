package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-04-20
 */
@ApiModel(value = "顶层映射")
public class BaseEntityDto {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;

    /**
     * 创建人Id
     */
    @ApiModelProperty(value = "创建人Id", name = "CreatorId")
    @JsonProperty("CreatorId")
    private Long creatorId;

    /**
     * 创建人
     */
    @ApiModelProperty(value = "创建人", name = "Creator")
    @JsonProperty("Creator")
    private String creator;

    /**
     * 更新人Id
     */
    @ApiModelProperty(value = "更新人Id", name = "UpdatorId")
    @JsonProperty("UpdatorId")
    private Long updatorId;

    /**
     * 更新人
     */
    @ApiModelProperty(value = "更新人", name = "Updator")
    @JsonProperty("Updator")
    private String updator;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间", name = "CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间", name ="UpdateTime" )
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;



    /**
     * 是否删除
     */
    @ApiModelProperty(value = "是否删除", name = "IsDel")
    @JsonProperty("IsDel")
    private Boolean isDel;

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

    public Boolean getDel() {
        return isDel;
    }

    public void setDel(Boolean del) {
        isDel = del;
    }
}
