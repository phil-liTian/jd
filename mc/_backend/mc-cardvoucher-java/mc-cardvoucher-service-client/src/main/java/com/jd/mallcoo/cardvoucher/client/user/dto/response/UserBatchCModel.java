package com.jd.mallcoo.cardvoucher.client.user.dto.response;

public class UserBatchCModel {
    /**
     * MallID
     */
    private long MallID;

    /**
     * 用户ID
     */
    private long UserID;

    /**
     * 头像
     */
    private String Avatar;

    /**
     * 昵称
     */
    private String NickName;

    /**
     * 手机（登录账号）
     */
    private String Mobile;

    /**
     * 卡号
     */
    private String CardNo;

    /**
     * 支付宝用户ID
     */
    private String AliPayUID;

    /**
     * 微信OauthID
     */
    private String WXOauthID;

    /**
     * 新美大UID
     */
    private String MeiTuanUID;

    /**
     * 会员卡类型ID
     */
    private Long CardTypeID;

    /**
     * 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    private String RefID;

    /**
     * 姓名
     */
    private String UserName;

    /**
     * AppID
     */
    private String AppID;

    /**
     * 企业微信OauthID
     */
    private String EnterpriseWeChatOauthID;

    public UserBatchCModel() {
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public String getAvatar() {
        return Avatar;
    }

    public void setAvatar(String Avatar) {
        this.Avatar = Avatar;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String NickName) {
        this.NickName = NickName;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String Mobile) {
        this.Mobile = Mobile;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String CardNo) {
        this.CardNo = CardNo;
    }

    public String getAliPayUID() {
        return AliPayUID;
    }

    public void setAliPayUID(String AliPayUID) {
        this.AliPayUID = AliPayUID;
    }

    public String getWXOauthID() {
        return WXOauthID;
    }

    public void setWXOauthID(String WXOauthID) {
        this.WXOauthID = WXOauthID;
    }

    public String getMeiTuanUID() {
        return MeiTuanUID;
    }

    public void setMeiTuanUID(String MeiTuanUID) {
        this.MeiTuanUID = MeiTuanUID;
    }

    public Long getCardTypeID() {
        return CardTypeID;
    }

    public void setCardTypeID(Long CardTypeID) {
        this.CardTypeID = CardTypeID;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String RefID) {
        this.RefID = RefID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String UserName) {
        this.UserName = UserName;
    }

    public String getAppID() {
        return AppID;
    }

    public void setAppID(String AppID) {
        this.AppID = AppID;
    }

    public String getEnterpriseWeChatOauthID() {
        return EnterpriseWeChatOauthID;
    }

    public void setEnterpriseWeChatOauthID(String EnterpriseWeChatOauthID) {
        this.EnterpriseWeChatOauthID = EnterpriseWeChatOauthID;
    }
}
