package com.jd.mallcoo.cardvoucher.client.user.dto.request;


/**
 * 获取用户信息请求
 */
public class UserGetRequest {

    /**
     * 商场ID
     */
    private long MallID;

    /**
     * 手机号(标准版通过手机号方式查询暂不支持)
     */
    private String Mobile;

    /**
     * 用户ID
     */
    private long UID;

    /**
     * OpenID
     */
    private String OpenID;

    /**
     * SNSType（枚举类型：SNSType）
     */
    private int SNSType;

    /**
     * 是否只查询用户
     */
    private boolean IsQueryOnlyUser;

    // Getters and Setters

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String Mobile) {
        this.Mobile = Mobile;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public String getOpenID() {
        return OpenID;
    }

    public void setOpenID(String OpenID) {
        this.OpenID = OpenID;
    }

    public int getSNSType() {
        return SNSType;
    }

    public void setSNSType(int SNSType) {
        this.SNSType = SNSType;
    }

    public boolean getIsQueryOnlyUser() {
        return IsQueryOnlyUser;
    }

    public void setIsQueryOnlyUser(boolean IsQueryOnlyUser) {
        this.IsQueryOnlyUser = IsQueryOnlyUser;
    }

    public String getSearchKey() {
        return "mid:" + MallID + ",mobile:" + Mobile;
    }
}
