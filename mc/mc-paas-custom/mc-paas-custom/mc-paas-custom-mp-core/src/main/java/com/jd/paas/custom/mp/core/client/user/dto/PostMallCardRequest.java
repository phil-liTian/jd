package com.jd.paas.custom.mp.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostMallCardRequest {
    private MallCardPostCModel MallCardPostCModel;
    private String UserInfo;

    @Min(0)
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallID ;

    public MallCardPostCModel getMallCardPostCModel() {
        return MallCardPostCModel;
    }

    public void setMallCardPostCModel(MallCardPostCModel mallCardPostCModel) {
        MallCardPostCModel = mallCardPostCModel;
    }

    public String getUserInfo() {
        return UserInfo;
    }

    public void setUserInfo(String userInfo) {
        UserInfo = userInfo;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
