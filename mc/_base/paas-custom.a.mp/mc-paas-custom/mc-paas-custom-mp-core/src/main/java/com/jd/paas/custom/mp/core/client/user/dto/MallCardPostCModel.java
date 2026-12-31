package com.jd.paas.custom.mp.core.client.user.dto;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class MallCardPostCModel {

    /**
     * //
     * // 摘要:
     * //     安卓|1
     * Android = 1,
     * //
     * // 摘要:
     * //     苹果|2
     * IOS,
     * //
     * // 摘要:
     * //     网站|3
     * Web,
     * //
     * // 摘要:
     * //     商家设备
     * ShopDevice,
     * //
     * // 摘要:
     * //     微信接口
     * Weixin,
     * //
     * // 摘要:
     * //     Portal
     * Portal,
     * //
     * // 摘要:
     * //     支付宝App
     * AliPay,
     * //
     * // 摘要:
     * //     车场成万定制
     * Park_ChenWan,
     * //
     * // 摘要:
     * //     平安付
     * PinganFU,
     * //
     * // 摘要:
     * //     新美大
     * MeiTuan,
     * //
     * // 摘要:
     * //     微信小程序
     * MiniWeixin,
     * //
     * // 摘要:
     * //     微信会员卡
     * WeixinCard,
     * //
     * // 摘要:
     * //     美味
     * Meiwei,
     * //
     * // 摘要:
     * //     及刻快应用
     * JiKeKuaiYingYong,
     * //
     * // 摘要:
     * //     淘宝
     * Taobao,
     * //
     * // 摘要:
     * //     招商银行
     * CMB,
     * //
     * // 摘要:
     * //     管理后台
     * ManagementBackstage,
     * //
     * // 摘要:
     * //     Pos
     * Pos
     */
    public Integer DataSource;
    private String BusinessSourceData;
    private Integer BusinessSourceID;
    private String IP;
    private Long InvitedUID;
    private Long UID;
    private Long MallID;
    private Long CardTypeID;
    private String LightUID;
    private String Mobile;
    private String Pwd;
    private Boolean IsChangeCard;
    private String RefID;
    private String UnionID;
    private String Access_Token;
    private String MiniOpenID;
    private String OauthID;
    private Long ID;
    private Long UpdatorID;
    private String Updator;

    public Integer getDataSource() {
        return DataSource;
    }

    public void setDataSource(Integer dataSource) {
        DataSource = dataSource;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public Integer getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(Integer businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getIP() {
        return IP;
    }

    public void setIP(String IP) {
        this.IP = IP;
    }

    public Long getInvitedUID() {
        return InvitedUID;
    }

    public void setInvitedUID(Long invitedUID) {
        InvitedUID = invitedUID;
    }

    public Long getUID() {
        return UID;
    }

    public void setUID(Long UID) {
        this.UID = UID;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Long getCardTypeID() {
        return CardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        CardTypeID = cardTypeID;
    }

    public String getLightUID() {
        return LightUID;
    }

    public void setLightUID(String lightUID) {
        LightUID = lightUID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getPwd() {
        return Pwd;
    }

    public void setPwd(String pwd) {
        Pwd = pwd;
    }

    public Boolean getChangeCard() {
        return IsChangeCard;
    }

    public void setChangeCard(Boolean changeCard) {
        IsChangeCard = changeCard;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String refID) {
        RefID = refID;
    }

    public String getUnionID() {
        return UnionID;
    }

    public void setUnionID(String unionID) {
        UnionID = unionID;
    }

    public String getAccess_Token() {
        return Access_Token;
    }

    public void setAccess_Token(String access_Token) {
        Access_Token = access_Token;
    }

    public String getMiniOpenID() {
        return MiniOpenID;
    }

    public void setMiniOpenID(String miniOpenID) {
        MiniOpenID = miniOpenID;
    }

    public String getOauthID() {
        return OauthID;
    }

    public void setOauthID(String oauthID) {
        OauthID = oauthID;
    }

    public Long getID() {
        return ID;
    }

    public void setID(Long ID) {
        this.ID = ID;
    }

    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }
}
