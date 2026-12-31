package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 转台请求
 */
public class ChangeDeskRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "预约id", required = true)
    private Long id;
    @ApiModelProperty(value = "原桌面id", required = true)
    private Long sourceId;

    @ApiModelProperty(value = "目标桌面id", required = true)
    private Long targetId;

    @ApiModelProperty(value = "目标桌面名称", required = true)
    private String targetName;

    @ApiModelProperty(value = "预约人数", required = true, example = "2")
    private Integer personCount;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getSourceId() {
        return sourceId;
    }

    public void setSourceId(Long sourceId) {
        this.sourceId = sourceId;
    }

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long targetId) {
        this.targetId = targetId;
    }

    public Integer getPersonCount() {
        return personCount;
    }

    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }

    public String getTargetName() {
        return targetName;
    }

    public void setTargetName(String targetName) {
        this.targetName = targetName;
    }
}