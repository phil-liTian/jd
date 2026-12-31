package com.jd.mallcoo.open.contract.openapi.dto;

public class MpUserTokenDTO {

    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    private String openUserId;

    /**
     * 用户昵称
     */
    private String nickName;

    /**
     * 真实姓名
     */
    private String realName;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 公司
     */
    private String company;

    /**
     * 用户身份
     */
    private Integer identityType;

    /**
     * 用户Token
     */
    private String userToken;

    /**
     * 商户ID
     */
    private long mcShopId;

    /**
     * 外部ID
     */
    private String devShopId;

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public Integer getIdentityType() {
        return identityType;
    }

    public void setIdentityType(Integer identityType) {
        this.identityType = identityType;
    }

    public String getUserToken() {
        return userToken;
    }

    public void setUserToken(String userToken) {
        this.userToken = userToken;
    }

    public long getMcShopId() {
        return mcShopId;
    }

    public void setMcShopId(long mcShopId) {
        this.mcShopId = mcShopId;
    }

    public String getDevShopId() {
        return devShopId;
    }

    public void setDevShopId(String devShopId) {
        this.devShopId = devShopId;
    }
}
