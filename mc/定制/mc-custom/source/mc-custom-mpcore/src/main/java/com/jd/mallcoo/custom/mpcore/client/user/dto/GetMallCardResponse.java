package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class GetMallCardResponse {

    /**
     * 主键
     */
    @JsonProperty("ID")
    private long ID;

    /**
     * 微信OpenID
     */
    @JsonProperty("AauthID")
    private String AauthID;

    /**
     * 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    @JsonProperty("RefID")
    private String RefID;

    /**
     * 商场id
     */

    @JsonProperty("MallID")
    private long MallID;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    private long UID;

    @JsonProperty("CardTypeID")
    private Integer CardTypeID;

    /**
     * 会员卡等级0~20
     */
    @JsonProperty("CardLevel")
    private int CardLevel;

    /**
     * 当前会员卡名称（等级）
     */

    @JsonProperty("CardTitle")
    private String CardTitle;

    /**
     * 当前会员卡名称（等级）
     */

    @JsonProperty("CardCode")
    private String cardCode;

    /**
     * 积分(当前拥有的)
     */

    @JsonProperty("Bonus")
    private double Bonus;

    /**
     * 缓存积分
     */

    @JsonProperty("CacheBonus")
    private double CacheBonus;

    /**
     * 积分(累计的)
     */

    @JsonProperty("TotalBonus")
    private double TotalBonus;

    /**
     * 消费总额
     */

    @JsonProperty("TotalConsume")
    private double TotalConsume;

    /**
     * 卡号 （会员卡卡号）
     */

    @JsonProperty("CardNo")
    private String CardNo;

    /**
     * 手机号
     */

    @JsonProperty("Mobile")
    private String Mobile;

    /**
     * 使用积分是否需要密码
     */

    @JsonProperty("IsNeedPwd")
    private boolean IsNeedPwd;

    /**
     * 卡图片
     */

    @JsonProperty("CardPhoto")
    private String CardPhoto;

    /**
     * 会员卡二维码
     */

    @JsonProperty("QrCode")
    private String QrCode;

    /**
     * 条形码
     */

    @JsonProperty("BarCode")
    private String BarCode;

    /**
     * 动态码刷新时间
     */

    @JsonProperty("RefreshTime")
    private int RefreshTime;

    /**
     * 验证码
     */

    @JsonProperty("VerificationCode")
    private String VerificationCode;

    /**
     * 条形码二维码是否自定义0:不自定义，1：条形码二维码都自定义，2：只有条形码自定义，3：只有二维码自定义，目前只有0,1两种类型）
     */

    @JsonProperty("IsCodeCustom")
    private int IsCodeCustom;

    /**
     * 异步卡开失败状态码(7:超时，1成功，其他是失败)
     */

    @JsonProperty("SyncErrCode")
    private int SyncErrCode;

    /**
     * 是否绑卡
     */

    @JsonProperty("IsBindCard")
    private boolean IsBindCard;

    /**
     * 异步卡开失败状态码(7:超时，1成功，其他是失败)
     * 0:不存在
     * 1:处理中
     * 2：成功
     * 3：失败
     *
     */

    @JsonProperty("SyncState")
    private int SyncState;

    /**
     * 异步开卡提示
     */

    @JsonProperty("SyncMsg")
    private String SyncMsg;

    /**
     * 创建时间
     */
    private String CreateTime;

    /**
     * 升级后会员卡名称
     */

    @JsonProperty("CardTitleUP")
    private String CardTitleUP;

    /**
     * 升级所需积分
     */

    @JsonProperty("UpdateBonus")
    private double UpdateBonus;

    /**
     * 会员卡升级起始积分
     */

    @JsonProperty("CardDegreedeBonus")
    private double CardDegreedeBonus;

    /**
     * 状态
     * -1：删除
     * 0：禁用或冻结
     * 1：启用或正常
     */

    @JsonProperty("Status")
    private int Status;
    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 市ID
     */

    @JsonProperty("CityID")
    private long CityID;

    /**
     * 用户登录密码
     */

    @JsonProperty("Pwd")
    private String Pwd;

    /**
     * 是否开启会员卡自动升级
     */

    @JsonProperty("IsCardAutoUpgrade")
    private boolean IsCardAutoUpgrade;

    /**
     * 业务来源ID{开放平台：1}
     */

    @JsonProperty("BusinessSourceID")
    private int BusinessSourceID;

    /**
     * 业务来源自定义数据
     */

    @JsonProperty("BusinessSourceData")
    private String BusinessSourceData;

    /**
     * 数据来源
     * 安卓|1
     * 苹果|2
     * 网站|3
     * 商家设备|4
     * 微信接口|5
     * Portal|6
     * 支付宝App|7
     * 车场成万定制|8
     * 平安付|9
     * 新美大|10
     * 微信小程序|11
     * 微信会员卡|12
     * 美味|13
     * 及刻快应用|14
     * 淘宝|15
     * 招商银行|16
     * 管理后台|17
     * Pos|18
     */

    @JsonProperty("DataSource")
    private Integer DataSource;

    /**
     * 开卡时间
     */

    private String ApplyTime;
    /**
     * 来源商场
     */
    @JsonProperty("SourceMallID")
    private Long sourceMallID;

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Long getSourceMallID() {
        return sourceMallID;
    }

    public void setSourceMallID(Long sourceMallID) {
        this.sourceMallID = sourceMallID;
    }

    public long getID() {
        return ID;
    }

    public void setID(long iD) {
        ID = iD;
    }

    public String getAauthID() {
        return AauthID;
    }

    public void setAauthID(String aauthID) {
        AauthID = aauthID;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String refID) {
        RefID = refID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long uID) {
        UID = uID;
    }

    public Integer getCardTypeID() {
        return CardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        CardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return CardLevel;
    }

    public void setCardLevel(int cardLevel) {
        CardLevel = cardLevel;
    }

    public String getCardTitle() {
        return CardTitle;
    }

    public void setCardTitle(String cardTitle) {
        CardTitle = cardTitle;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }

    public double getCacheBonus() {
        return CacheBonus;
    }

    public void setCacheBonus(double cacheBonus) {
        CacheBonus = cacheBonus;
    }

    public double getTotalBonus() {
        return TotalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        TotalBonus = totalBonus;
    }

    public double getTotalConsume() {
        return TotalConsume;
    }

    public void setTotalConsume(double totalConsume) {
        TotalConsume = totalConsume;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public boolean isIsNeedPwd() {
        return IsNeedPwd;
    }

    public void setIsNeedPwd(boolean isNeedPwd) {
        IsNeedPwd = isNeedPwd;
    }

    public String getCardPhoto() {
        return CardPhoto;
    }

    public void setCardPhoto(String cardPhoto) {
        CardPhoto = cardPhoto;
    }

    public String getQrCode() {
        return QrCode;
    }

    public void setQrCode(String qrCode) {
        QrCode = qrCode;
    }

    public String getBarCode() {
        return BarCode;
    }

    public void setBarCode(String barCode) {
        BarCode = barCode;
    }

    public int getRefreshTime() {
        return RefreshTime;
    }

    public void setRefreshTime(int refreshTime) {
        RefreshTime = refreshTime;
    }

    public String getVerificationCode() {
        return VerificationCode;
    }

    public void setVerificationCode(String verificationCode) {
        VerificationCode = verificationCode;
    }

    public int getIsCodeCustom() {
        return IsCodeCustom;
    }

    public void setIsCodeCustom(int isCodeCustom) {
        IsCodeCustom = isCodeCustom;
    }

    public int getSyncErrCode() {
        return SyncErrCode;
    }

    public void setSyncErrCode(int syncErrCode) {
        SyncErrCode = syncErrCode;
    }

    public boolean isIsBindCard() {
        return IsBindCard;
    }

    public void setIsBindCard(boolean isBindCard) {
        IsBindCard = isBindCard;
    }

    public int getSyncState() {
        return SyncState;
    }

    public void setSyncState(int syncState) {
        SyncState = syncState;
    }

    public String getSyncMsg() {
        return SyncMsg;
    }

    public void setSyncMsg(String syncMsg) {
        SyncMsg = syncMsg;
    }

    public LocalDateTime getCreateTime() {
        return DateTimeUtil.getLocalDateTimeFromStr((CreateTime + "").replace("T", " "), null);
    }


    public void setCreateTime(String createTime) {
        CreateTime = createTime;
    }

    public String getCardTitleUP() {
        return CardTitleUP;
    }

    public void setCardTitleUP(String cardTitleUP) {
        CardTitleUP = cardTitleUP;
    }

    public double getUpdateBonus() {
        return UpdateBonus;
    }

    public void setUpdateBonus(double updateBonus) {
        UpdateBonus = updateBonus;
    }

    public double getCardDegreedeBonus() {
        return CardDegreedeBonus;
    }

    public void setCardDegreedeBonus(double cardDegreedeBonus) {
        CardDegreedeBonus = cardDegreedeBonus;
    }

    public int getStatus() {
        return Status;
    }

    public void setStatus(int status) {
        Status = status;
    }

    public long getCityID() {
        return CityID;
    }

    public void setCityID(long cityID) {
        CityID = cityID;
    }

    public String getPwd() {
        return Pwd;
    }

    public void setPwd(String pwd) {
        Pwd = pwd;
    }

    public boolean isIsCardAutoUpgrade() {
        return IsCardAutoUpgrade;
    }

    public void setIsCardAutoUpgrade(boolean isCardAutoUpgrade) {
        IsCardAutoUpgrade = isCardAutoUpgrade;
    }

    public int getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public Integer getDataSource() {
        return DataSource;
    }

    public void setDataSource(Integer dataSource) {
        DataSource = dataSource;
    }

    public LocalDateTime getApplyTime() {
        return DateTimeUtil.getLocalDateTimeFromStr((ApplyTime + "").replace("T", " "), null);
    }

    public void setApplyTime(String applyTime) {
        ApplyTime = applyTime;
    }

}
