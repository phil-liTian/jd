package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class ExternalLinksRequest extends BasePageRequest {
    /**
     * 标题(模糊搜索)
     */
    @JsonProperty(value = "Title")
    @ApiModelProperty(name = "Title",value = "标题(模糊搜索)")
    private String title;

    /**
     * 塘Id
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘Id")
    private long circleId;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }
}
