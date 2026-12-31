package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-07-26
 */
public class SubmitCommentRequest extends BaseMallIDRequest {
    /**
     * 星极
     */
    @JsonProperty("StarLevel")
    private int  starLevel;
    /**
     * 标签ID
     */
    @JsonProperty("LabelId")
    private Integer labelId;
    /**
     * 反馈详情
     */
    @JsonProperty("Content")
    private String content;

    public int getStarLevel() {
        return starLevel;
    }

    public void setStarLevel(int starLevel) {
        this.starLevel = starLevel;
    }

    public Integer getLabelId() {
        return labelId;
    }

    public void setLabelId(Integer labelId) {
        this.labelId = labelId;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
