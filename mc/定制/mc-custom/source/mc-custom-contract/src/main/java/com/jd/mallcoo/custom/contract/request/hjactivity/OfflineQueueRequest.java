package com.jd.mallcoo.custom.contract.request.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class OfflineQueueRequest extends GetQueueConfigRequest{

    @ApiModelProperty(value = "用户手机号")
    private String mobile;

    @ApiModelProperty("排队人数")
    private Integer count;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}
