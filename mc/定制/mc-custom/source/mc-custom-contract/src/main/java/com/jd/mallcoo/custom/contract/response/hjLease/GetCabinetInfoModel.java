package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

public class GetCabinetInfoModel {
    @ApiModelProperty(value = "大柜个数")
    private String largeCount;

    @ApiModelProperty(value = "中柜个数")
    private String mediumCount;

    @ApiModelProperty(value = "小柜个数")
    private String smallCount;

    public String getLargeCount() {
        return largeCount;
    }

    public void setLargeCount(String largeCount) {
        this.largeCount = largeCount;
    }

    public String getMediumCount() {
        return mediumCount;
    }

    public void setMediumCount(String mediumCount) {
        this.mediumCount = mediumCount;
    }

    public String getSmallCount() {
        return smallCount;
    }

    public void setSmallCount(String smallCount) {
        this.smallCount = smallCount;
    }
}
