package com.jd.mallcoo.custom.contract.request.advertise;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jdd.mallcoo.user.login.BaseRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Description
 *
 * @Author qianbingshun.1
 * @Date 2026/1/5 11:52
 **/
public class AdvertisePMQueryRequest extends BasePageRequest {

    @ApiModelProperty("小程序APPID")
    private String miniProgramAppId;

    @ApiModelProperty("小程序名称")
    private String miniProgramAppName;

    @ApiModelProperty("启用状态 0-禁用 1-启用")
    private Integer enableStatus;



    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String getMiniProgramAppName() {
        return miniProgramAppName;
    }

    public void setMiniProgramAppName(String miniProgramAppName) {
        this.miniProgramAppName = miniProgramAppName;
    }

    public Integer getEnableStatus() {
        return enableStatus;
    }

    public void setEnableStatus(Integer enableStatus) {
        this.enableStatus = enableStatus;
    }
}
