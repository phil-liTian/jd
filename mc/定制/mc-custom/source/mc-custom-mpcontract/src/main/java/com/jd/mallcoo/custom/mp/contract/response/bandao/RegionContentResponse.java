package com.jd.mallcoo.custom.mp.contract.response.bandao;

import io.swagger.annotations.ApiModelProperty;

/**
 * 区域内容响应
 */
public class RegionContentResponse {
    
    @ApiModelProperty(value = "区域ID")
    private String regionId;
    
    @ApiModelProperty(value = "区域名称")
    private String regionName;
    
    @ApiModelProperty(value = "区域编码")
    private String regionCode;

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public String getRegionName() {
        return regionName;
    }

    public void setRegionName(String regionName) {
        this.regionName = regionName;
    }

    public String getRegionCode() {
        return regionCode;
    }

    public void setRegionCode(String regionCode) {
        this.regionCode = regionCode;
    }

}