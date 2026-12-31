package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetDeviceListRequest extends BasePageRequest {

    @ApiModelProperty(value = "注册区域编码")
    private String areaNo;

    public String getAreaNo() {
        return areaNo;
    }

    public void setAreaNo(String areaNo) {
        this.areaNo = areaNo;
    }
}
