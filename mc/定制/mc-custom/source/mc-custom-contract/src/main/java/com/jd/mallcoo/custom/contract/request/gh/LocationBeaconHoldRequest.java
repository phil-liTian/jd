package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-10-23
 */
public class LocationBeaconHoldRequest extends BaseMallIDRequest {

    /**
     * 第三方接口所需的Key
     */
    @JsonProperty("Key")
    @ApiModelProperty(value = "第三方接口所需的Key")
    private  String key;
    /**
     * 第三方接口所需的data
     */

    @JsonProperty("Data")
    @ApiModelProperty(value = "第三方接口所需的data")
    private  String data;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }
}
