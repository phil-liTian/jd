package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
public class CommunityTopicDto extends BaseEntityDto {
    /**
     * 标签名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 大标签名称
     */
    @JsonProperty(value = "LabelName")
    private String labelName;
    /**
     * 大标签ID
     */
    @JsonProperty(value = "LabelId")
    private long labelId;
    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private int status;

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

    public long getLabelId() {
        return labelId;
    }

    public void setLabelId(long labelId) {
        this.labelId = labelId;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
