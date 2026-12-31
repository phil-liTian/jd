package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 可领取绿色积分值
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
public class CanReceiveIntegralDto {
    /**
     * 绿色积分值
     */
    @ApiModelProperty(value = "绿色积分值",name = "Integral")
    @JsonProperty("Integral")
    private long integral;
    /**
     * id
     */
    @ApiModelProperty(value = "id",name = "Id")
    @JsonProperty("Id")
    private long id;

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
