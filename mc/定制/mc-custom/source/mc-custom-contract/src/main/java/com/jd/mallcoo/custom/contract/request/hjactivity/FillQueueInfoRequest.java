package com.jd.mallcoo.custom.contract.request.hjactivity;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class FillQueueInfoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "排队编号")
    private String configNo;

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    @ApiModelProperty("排队人数")
    private int count;

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }
}
