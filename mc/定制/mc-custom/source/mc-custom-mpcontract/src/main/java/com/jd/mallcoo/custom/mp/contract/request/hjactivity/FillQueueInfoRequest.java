package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class FillQueueInfoRequest extends BaseMallIDRequest {

    @ApiModelProperty("排队人数")
    private Integer count;

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}
