package com.jd.mallcoo.cardvoucher.client.user.dto.response;

/**
 * 批量用户查询的单条用户信息（NodeID 形态），对应 user-service 的 UserBatchCModel。
 * 作为 {@link NodeUserBatchDicCModel} 字典的 value。
 */
public class NodeUserBatchCModel {

    /** 组织节点ID（对应老接口 MallID，经代理反查转换） */
    private Long NodeID;

    /** 用户ID，透传不转换 */
    private long UserID;

    /** 头像 */
    private String Avatar;

    /** 昵称 */
    private String NickName;

    /** 手机号 */
    private String Mobile;

    /** 卡号 */
    private String CardNo;

    /** 支付宝用户标识 AliPayUID */
    private String AliPayUID;

    /** 微信授权标识 WXOauthID */
    private String WXOauthID;

    /** 美团用户标识 MeiTuanUID */
    private String MeiTuanUID;

    /** 卡类型ID */
    private Long CardTypeID;

    /** 引用ID，与查询项 RefID 对应 */
    private String RefID;

    /** 用户名 */
    private String UserName;

    /** 应用ID AppID */
    private String AppID;

    /** 企业微信授权标识 */
    private String EnterpriseWeChatOauthID;

    public NodeUserBatchCModel() {
    }

    public Long getNodeID() {
        return NodeID;
    }

    public void setNodeID(Long NodeID) {
        this.NodeID = NodeID;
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