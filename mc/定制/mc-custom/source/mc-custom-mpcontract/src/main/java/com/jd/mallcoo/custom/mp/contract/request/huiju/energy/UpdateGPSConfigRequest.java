package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateGPSConfigRequest extends BaseMallIDRequest {

    /**
     * GPS 半径范围
     */
    @ApiModelProperty(value = "GPS 半径范围")
    private Integer gpsRadius;

    public Integer getGpsRadius() {
        return gpsRadius;
    }

    public void setGpsRadius(Integer gpsRadius) {
        this.gpsRadius = gpsRadius;
    }
}
