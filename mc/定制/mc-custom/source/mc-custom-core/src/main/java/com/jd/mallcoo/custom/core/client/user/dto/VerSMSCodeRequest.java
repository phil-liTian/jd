package com.jd.mallcoo.custom.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class VerSMSCodeRequest {
    @JsonProperty("MallID")
    private long mallID;

    @JsonProperty("Mobile")
    private String mobile;

    @JsonProperty("VCode")
    private String vCode;

    /**
     *         [Description("注册")]
     *         Register = 1,
     *         [Description("登录")]
     *         Login,
     *         [Description("忘记密码")]
     *         GogetPwd,
     *         [Description("修改密码")]
     *         ChangePwd,
     *         [Description("绑定手机")]
     *         BindMobile,
     *         [Description("积分兑换")]
     *         BonusExchange,
     *         [Description("更换手机号")]
     *         ChangeMobile,
     *         [Description("切换账号")]
     *         ChangeAccount
     */
    @JsonProperty("SMSType")
    private Integer smsType;

    @JsonProperty("OauthID")
    private String oauthID;

    @JsonProperty("SNSType")
    private Integer snsType;

    @JsonProperty("Keyword")
    private String keyword;

    /**
     *         //     注册|1
     *         Register = 1,
     *         //     重置密码|2
     *         ResetPassword,
     *         //     修改手机|3
     *         UpdatePhone,
     *         //     登录|4
     *         Login,
     *         //     购买团购|5
     *         BuyTuan,
     *         //     实名认证 | 6
     *         RealNameAuth
     */
    @JsonProperty("Scene")
    private Integer scene;

    @JsonProperty("GraphicType")
    private int graphicType;

    @JsonProperty("GraphicVCode")
    private String graphicVCode;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getSmsType() {
        return smsType;
    }

    public void setSmsType(Integer smsType) {
        this.smsType = smsType;
    }

    public String getOauthID() {
        return oauthID;
    }

    public void setOauthID(String oauthID) {
        this.oauthID = oauthID;
    }

    public Integer getSnsType() {
        return snsType;
    }

    public void setSnsType(Integer snsType) {
        this.snsType = snsType;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getScene() {
        return scene;
    }

    public void setScene(Integer scene) {
        this.scene = scene;
    }

    public int getGraphicType() {
        return graphicType;
    }

    public void setGraphicType(int graphicType) {
        this.graphicType = graphicType;
    }

    public String getGraphicVCode() {
        return graphicVCode;
    }

    public void setGraphicVCode(String graphicVCode) {
        this.graphicVCode = graphicVCode;
    }
}
