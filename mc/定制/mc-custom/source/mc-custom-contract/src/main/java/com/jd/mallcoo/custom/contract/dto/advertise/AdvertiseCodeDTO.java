package com.jd.mallcoo.custom.contract.dto.advertise;

import com.alibaba.fastjson.annotation.JSONField;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Description 广告code
 * @Author qianbingshun.1
 * @Date 2026/1/4 16:39
 **/
public class AdvertiseCodeDTO {

    @JsonProperty("MallID")
    @ApiModelProperty("项目ID")
    private Long mallId;

    @ApiModelProperty("小程序appId")
    private String miniProgramAppId;

    @ApiModelProperty("启用状态")
    private Boolean enableStatus;

    @ApiModelProperty("开屏广告code")
    private String openScreenAdvertiseCode;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public Boolean getEnableStatus() {
        return enableStatus;
    }

    public void setEnableStatus(Boolean enableStatus) {
        this.enableStatus = enableStatus;
    }

    public String getOpenScreenAdvertiseCode() {
        return openScreenAdvertiseCode;
    }

    public void setOpenScreenAdvertiseCode(String openScreenAdvertiseCode) {
        this.openScreenAdvertiseCode = openScreenAdvertiseCode;
    }

}
