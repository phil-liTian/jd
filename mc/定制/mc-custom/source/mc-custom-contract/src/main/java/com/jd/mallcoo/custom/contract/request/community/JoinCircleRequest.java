package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class JoinCircleRequest extends BaseMallIDRequest {
    /**
     * 塘Id
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘Id")
    private long circleId;
    /**
     * 类型
     * 1：订阅
     * 2：取消订阅
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：订阅；2：取消订阅）")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }
}
