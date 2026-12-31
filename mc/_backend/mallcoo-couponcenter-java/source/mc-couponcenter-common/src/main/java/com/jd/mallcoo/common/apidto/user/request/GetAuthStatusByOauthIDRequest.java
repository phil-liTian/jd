package com.jd.mallcoo.common.apidto.user.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取认证状态请求
 */
@ApiModel("获取认证状态请求")
public class GetAuthStatusByOauthIDRequest {

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "OAuth ID", required = true)
    private String OauthID;

    @ApiModelProperty(value = "用户ID", required = true)
    private long UserID;

    @ApiModelProperty(value = "SNS类型（SNSType枚举）", required = true)
    private int SNSType;

    public GetAuthStatusByOauthIDRequest() {
        this.SNSType = 3; // 默认为WeiXin
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getOauthID() {
        return OauthID;
    }

    public void setOauthID(String OauthID) {
        this.OauthID = OauthID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public int getSNSType() {
        return SNSType;
    }

    public void setSNSType(int SNSType) {
        this.SNSType = SNSType;
    }
}
