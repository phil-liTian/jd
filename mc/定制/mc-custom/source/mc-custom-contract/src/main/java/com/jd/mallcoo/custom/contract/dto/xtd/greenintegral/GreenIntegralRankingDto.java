package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-11
 */
public class GreenIntegralRankingDto {
    @ApiModelProperty(value = "昵称",name = "NickName")
    @JsonProperty("NickName")
    private String nickName;
    /**
     * 数量
     */
    @ApiModelProperty(value = "积分",name = "Integral")
    @JsonProperty("Integral")
    private long integral;

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }
}
