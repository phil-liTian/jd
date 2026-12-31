package com.jd.mallcoo.custom.contract.dto.szytjr;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class QueryMallCardRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "车牌号",name = "PlateNo")
    @JsonProperty("PlateNo")
    private String plateNo;

    @ApiModelProperty(value = "手机号",name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
