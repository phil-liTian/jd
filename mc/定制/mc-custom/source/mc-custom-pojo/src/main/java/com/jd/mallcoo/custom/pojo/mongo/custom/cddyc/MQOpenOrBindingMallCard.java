package com.jd.mallcoo.custom.pojo.mongo.custom.cddyc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "MQOpenOrBindingMallCard")
public class MQOpenOrBindingMallCard extends BaseIDEntity{

    /**
     * 性别
     * 0：未知，1：男，2：女
     */
    @Field(value = "Gender")
    private Integer gender;
    @Field(value = "IDNum")
    private String IDNum;
    @Field(value = "Birthday")
    private String birthday;
    @Field(value = "Address")
    private String address;
    @Field(value = "Business")
    private String business;
    @Field(value = "XingYUNCardNO")
    private String xingYUNCardNO;
    @Field(value = "CreatorID")
    private long creatorID;
    @Field(value = "UserName")
    private String userName;
    @Field(value = "Creator")
    private String creator;
    @Field(value = "Updator")
    private String updator;
    @Field(value = "MQCreateTime")
    private String mqCreateTime;
    @Field(value = "MQUpdateTime")
    private String mqUpdateTime;
    @Field(value = "Status")
    private int status;
    /**
     * 用户开卡来源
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
     */
    @Field(value = "DataSource")
    private Integer dataSource;
    @Field(value = "IsActive")
    private Boolean isActive;
    @Field(value = "InvitedUID")
    private long invitedUID;
    @Field(value = "UpdatorID")
    private long updatorID;
    @Field(value = "SyncTime")
    private String syncTime;
    @Field(value = "IsBindUser")
    private Boolean isBindUser;
    @Field(value = "AuthStatus")
    private int authStatus;
    @Field(value = "MQID")
    private long mqID;
    @Field(value = "ProjectType")
    private long projectType;
//    @Field(value = "MallID")
//    private long mallID;
    @Field(value = "UID")
    private long UID;
    @Field(value = "CardTypeID")
    private long cardTypeID;
    @Field(value = "CardTitle")
    private String cardTitle;
    @Field(value = "CardLevel")
    private int cardLevel;
    @Field(value = "CardNo")
    private String cardNo;
    @Field(value = "CacheBonus")
    private double cacheBonus;
    @Field(value = "Bonus")
    private double bonus;
    @Field(value = "TotalBonus")
    private double totalBonus;
    @Field(value = "TotalConsume")
    private double totalConsume;
    //
    // 摘要:
    //     开卡时间 如果为null则返回SyncTime，如果都为null，则返回当前时间
    @Field(value = "ApplyTime")
    private String applyTime;
    @Field(value = "Mobile")
    private String mobile;
    @Field(value = "RefID")
    private String refID;
    @Field(value = "IsFromThird")
    private Boolean isFromThird;
    //
    // 摘要:
    //     是否绑卡
    @Field(value = "IsBindCard")
    private Boolean isBindCard;
    //
    // 摘要:
    //     业务来源ID{开放平台：1}
    @Field(value = "BusinessSourceID")
    private int businessSourceID;
    //
    // 摘要:
    //     业务来源自定义数据
    @Field(value = "BusinessSourceData")
    private String businessSourceData;

    @Field(value = "IsFirstCard")
    private Boolean isFirstCard;
    @Field(value = "SourceMallID")
    private int sourceMallID;
    @Field(value = "SourceMallName")
    private String sourceMallName;

    /**
     * 数据状态
     * 0: 待领取
     * 1： 已领取
     */
    @Field(value = "BizStatus")
    private int bizStatus;

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public String getIDNum() {
        return IDNum;
    }

    public void setIDNum(String IDNum) {
        this.IDNum = IDNum;
    }

    public String getBirthday() {
        return birthday;
    }

    public void setBirthday(String birthday) {
        this.birthday = birthday;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getBusiness() {
        return business;
    }

    public void setBusiness(String business) {
        this.business = business;
    }

    public String getXingYUNCardNO() {
        return xingYUNCardNO;
    }

    public void setXingYUNCardNO(String xingYUNCardNO) {
        this.xingYUNCardNO = xingYUNCardNO;
    }

    public long getCreatorID() {
        return creatorID;
    }

    public void setCreatorID(long creatorID) {
        this.creatorID = creatorID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public String getMqCreateTime() {
        return mqCreateTime;
    }

    public void setMqCreateTime(String mqCreateTime) {
        this.mqCreateTime = mqCreateTime;
    }

    public String getMqUpdateTime() {
        return mqUpdateTime;
    }

    public void setMqUpdateTime(String mqUpdateTime) {
        this.mqUpdateTime = mqUpdateTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public Boolean getActive() {
        return isActive;
    }

    public void setActive(Boolean active) {
        isActive = active;
    }

    public long getInvitedUID() {
        return invitedUID;
    }

    public void setInvitedUID(long invitedUID) {
        this.invitedUID = invitedUID;
    }

    public long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(long updatorID) {
        this.updatorID = updatorID;
    }

    public String getSyncTime() {
        return syncTime;
    }

    public void setSyncTime(String syncTime) {
        this.syncTime = syncTime;
    }

    public Boolean getBindUser() {
        return isBindUser;
    }

    public void setBindUser(Boolean bindUser) {
        isBindUser = bindUser;
    }

    public int getAuthStatus() {
        return authStatus;
    }

    public void setAuthStatus(int authStatus) {
        this.authStatus = authStatus;
    }

    public long getMqID() {
        return mqID;
    }

    public void setMqID(long mqID) {
        this.mqID = mqID;
    }

    public long getProjectType() {
        return projectType;
    }

    public void setProjectType(long projectType) {
        this.projectType = projectType;
    }
//
//    public long getMallID() {
//        return mallID;
//    }
//
//    public void setMallID(long mallID) {
//        this.mallID = mallID;
//    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public double getCacheBonus() {
        return cacheBonus;
    }

    public void setCacheBonus(double cacheBonus) {
        this.cacheBonus = cacheBonus;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public double getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        this.totalBonus = totalBonus;
    }

    public double getTotalConsume() {
        return totalConsume;
    }

    public void setTotalConsume(double totalConsume) {
        this.totalConsume = totalConsume;
    }

    public String getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(String applyTime) {
        this.applyTime = applyTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public Boolean getFromThird() {
        return isFromThird;
    }

    public void setFromThird(Boolean fromThird) {
        isFromThird = fromThird;
    }

    public Boolean getBindCard() {
        return isBindCard;
    }

    public void setBindCard(Boolean bindCard) {
        isBindCard = bindCard;
    }

    public int getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Boolean getFirstCard() {
        return isFirstCard;
    }

    public void setFirstCard(Boolean firstCard) {
        isFirstCard = firstCard;
    }

    public int getSourceMallID() {
        return sourceMallID;
    }

    public void setSourceMallID(int sourceMallID) {
        this.sourceMallID = sourceMallID;
    }

    public String getSourceMallName() {
        return sourceMallName;
    }

    public void setSourceMallName(String sourceMallName) {
        this.sourceMallName = sourceMallName;
    }

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }
}
