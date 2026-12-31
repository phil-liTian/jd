package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class AlbumsPageRequest extends BasePageRequest {
    /**
     * 塘Id（可空）
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘Id（可空）")
    private Long circleId;
    /**
     *发布人UserId（可空）
     */
    @JsonProperty("UserId")
    @ApiModelProperty(name = "UserId",value = "发布人UserId（可空）")
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getCircleId() {
        return circleId;
    }

    public void setCircleId(Long circleId) {
        this.circleId = circleId;
    }
}
