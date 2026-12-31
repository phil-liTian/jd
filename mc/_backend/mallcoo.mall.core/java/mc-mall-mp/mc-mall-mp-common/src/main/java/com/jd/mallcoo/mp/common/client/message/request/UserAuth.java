package com.jd.mallcoo.mp.common.client.message.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "用户信息")
public class UserAuth {

    @JsonProperty("UserId")
    @Schema(description = "用户userId")
    private Long userId;

    @JsonProperty("Uuid")
    @Schema(description = "用户uuid")
    private String uuid;

    @JsonProperty("Mobile")
    @Schema(description = "用户手机号码")
    private String mobile;

    @JsonProperty("QyWechatUserId")
    @Schema(description = "C端用户企微UserId")
    private String qyWechatUserId;

    @JsonProperty("QyWechatCorpUserId")
    @Schema(description = "C端用户企微对应的客户经理Id")
    private String qyWechatCorpUserId;

    @JsonProperty("Source")
    @Schema(description = "平台Id，如果需要使用其他的平台Id发送信息，可以使用平台Id，1：微信公众号，2：微信小程序，3：支付宝，4、支付宝小程序")
    private Integer source;

    @JsonProperty("SourceUserId")
    @Schema(description = "平台中的userId，如微信公众号OpenId")
    private String sourceUserId;

    @JsonProperty("UserType")
    @Schema(description = "用户类型，默认是顾客，1：顾客，2：商户，3：商场")
    private Integer userType;



    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getQyWechatUserId() {
        return qyWechatUserId;
    }

    public void setQyWechatUserId(String qyWechatUserId) {
        this.qyWechatUserId = qyWechatUserId;
    }

    public String getQyWechatCorpUserId() {
        return qyWechatCorpUserId;
    }

    public void setQyWechatCorpUserId(String qyWechatCorpUserId) {
        this.qyWechatCorpUserId = qyWechatCorpUserId;
    }

    public Integer getSource() {
        return source;
    }

    public void setSource(Integer source) {
        this.source = source;
    }

    public String getSourceUserId() {
        return sourceUserId;
    }

    public void setSourceUserId(String sourceUserId) {
        this.sourceUserId = sourceUserId;
    }

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }
}
