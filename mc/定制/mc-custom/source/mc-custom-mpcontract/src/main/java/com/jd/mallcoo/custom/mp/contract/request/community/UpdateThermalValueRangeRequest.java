package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing
 * @date 2022-12-23
 * @description
 */
public class UpdateThermalValueRangeRequest extends BaseMallIDRequest {
    /**
     * 自动推荐帖热力值取值范围
     * 是几表示几天
     */
    @JsonProperty(value = "ThermalValueRange")
    private int thermalValueRange;

    public int getThermalValueRange() {
        return thermalValueRange;
    }

    public void setThermalValueRange(int thermalValueRange) {
        this.thermalValueRange = thermalValueRange;
    }
}
