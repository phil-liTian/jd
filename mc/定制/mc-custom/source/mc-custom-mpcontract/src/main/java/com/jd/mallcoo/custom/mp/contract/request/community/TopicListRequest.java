package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
public class TopicListRequest extends BasePageRequest {
    /**
     * 频道名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 大标签名称
     */
    @JsonProperty(value = "LabelName")
    private String labelName;
    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 关联状态
     * 1:关联
     * 0：未关联
     */
    @JsonProperty(value = "RelationStatus")
    private Integer relationStatus;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRelationStatus() {
        return relationStatus;
    }

    public void setRelationStatus(Integer relationStatus) {
        this.relationStatus = relationStatus;
    }
}
