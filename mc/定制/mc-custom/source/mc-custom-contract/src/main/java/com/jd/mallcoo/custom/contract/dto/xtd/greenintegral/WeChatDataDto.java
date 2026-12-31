package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-12
 */
public class WeChatDataDto {
    /**
     * 经度
     */
    @ApiModelProperty(value = "经度",name = "Longitude")
    @JsonProperty(value = "Longitude")
    private double longitude;
    /**
     * 纬度
     */
    @ApiModelProperty(value = "纬度",name = "latitude")
    @JsonProperty(value = "latitude")
    private double latitude;
    /**
     *当前步数
     */
    @ApiModelProperty(value = "当前步数",name = "Step")
    @JsonProperty(value = "Step")
    private long  step;

    /**
     * 总积分
     */
    @ApiModelProperty(value = "绿心",name = "GreenIntegral")
    @JsonProperty(value = "GreenIntegral")
    private long greenIntegral;

    /**
     * 会员积分
     */
    @ApiModelProperty(value = "会员积分",name = "Integral")
    @JsonProperty(value = "Integral")
    private double integral;

    public double getLongitude() {
        return longitude;
    }

    public void setLongitude(double longitude) {
        this.longitude = longitude;
    }

    public double getLatitude() {
        return latitude;
    }

    public void setLatitude(double latitude) {
        this.latitude = latitude;
    }

    public long getStep() {
        return step;
    }

    public void setStep(long step) {
        this.step = step;
    }


    public long getGreenIntegral() {
        return greenIntegral;
    }

    public void setGreenIntegral(long greenIntegral) {
        this.greenIntegral = greenIntegral;
    }

    public double getIntegral() {
        return integral;
    }

    public void setIntegral(double integral) {
        this.integral = integral;
    }
}
