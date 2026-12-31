package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-08-11
 */
public class MQOpenOrBindingMallCardRequest {
    /**
     * 自增主键
     */
    @JsonProperty("ID")
    private long id ;

    /**
     * 项目类型
     */
    @JsonProperty("ProjectType")
    private long projectType ;

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 用户UID[为0表示未绑定猫酷用户]
     */
    @JsonProperty("UID")
    private long userId ;

    /**
     * 会员卡类型ID
     */
    @JsonProperty("CardTypeID")
    private Long cardTypeId ;

    /**
     * 会员卡名称
     */
    @JsonProperty("CardTitle")
    private String cardTitle ;
    /**
     * 会员卡名称
     */
    @JsonProperty("CardTitle")
    private String cardLeve ;

    /**
     *  会员卡等级 [0~10 数字越大等级越高]
     */
    @JsonProperty("CardLevel")
    private Integer CardLevel ;
    /**
     * 卡号 （会员卡卡号）
     */
    @JsonProperty("CardNo")
    private String cardNo ;
    /**
     * 缓存积分
     */
    @JsonProperty("CacheBonus")
    private double cacheBonus ;

    /**
     * 积分(当前拥有的)
     */
    @JsonProperty("Bonus")
    private double Bonus ;

    /**
     * 积分(累计的)
     */
    @JsonProperty("TotalBonus")
    private double totalBonus ;
    /**
     * 消费总额
     */
    @JsonProperty("TotalConsume")
    private double totalConsume ;

    /**
     * 开卡时间
     */
    @JsonProperty("ApplyTime")
    private String applyTime ;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile ;

    /**
     * 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    @JsonProperty("RefID")
    private String refId ;
    /**
     * 是否来自第三方
     */
    @JsonProperty("IsFromThird")
    private boolean hasFromThird ;
    /**
     * 是否绑卡
     */
    @JsonProperty("IsBindCard")
    private boolean hasBindCard ;
    /**
     * 手机认证状态(词字段在2.0 版本中以迁至user表中，2.0发布后该字段废弃删除)
     */
    @JsonProperty("AuthStatus")
    private Integer authStatus ;
    /**
     * 是否绑定到用户
     */
    @JsonProperty("IsBindUser")
    private boolean hasBindUser ;
    /**
     * 同步时间（第三方会员卡同步）
     */
    @JsonProperty("SyncTime")
    private String syncTime ;
    /**
     *  业务来源ID{开放平台：1}
     */
    @JsonProperty("BusinessSourceID")
    private int businessSourceId ;
    /**
     * 业务来源自定义数据
     */
    @JsonProperty("BusinessSourceData")
    private String businessSourceData ;
    /**
     * BI同步数据时间
     */
    @JsonProperty("BISyncTime")
    private String bISyncTime ;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    private String createTime ;
    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    private String updateTime ;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status ;
    /**
     * 数据来源
     */
    @JsonProperty("DataSource")
    private Integer dataSource ;
    /**
     * 是否集团商场激活方式开卡
     */
    @JsonProperty("IsActive")
    private boolean hasActive ;
    /**
     * 邀请人UID
     */
    @JsonProperty("InvitedUID")
    private Long invitedUserId ;
    /**
     * 是否首次开卡
     */
    @JsonProperty("IsFirstCard")
    private boolean hasFirstCard ;
    /**
     * 开卡来源商场ID
     */
    @JsonProperty("SourceMallID")
    private long sourceMallId ;
    /**
     * 开卡来源商场名称
     */
    @JsonProperty("SourceMallName")
    private String sourceMallName ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getProjectType() {
        return projectType;
    }

    public void setProjectType(long projectType) {
        this.projectType = projectType;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return CardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        CardLevel = cardLevel;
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
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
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

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public boolean isHasFromThird() {
        return hasFromThird;
    }

    public void setHasFromThird(boolean hasFromThird) {
        this.hasFromThird = hasFromThird;
    }

    public boolean isHasBindCard() {
        return hasBindCard;
    }

    public void setHasBindCard(boolean hasBindCard) {
        this.hasBindCard = hasBindCard;
    }

    public Integer getAuthStatus() {
        return authStatus;
    }

    public void setAuthStatus(Integer authStatus) {
        this.authStatus = authStatus;
    }

    public boolean isHasBindUser() {
        return hasBindUser;
    }

    public void setHasBindUser(boolean hasBindUser) {
        this.hasBindUser = hasBindUser;
    }

    public String getSyncTime() {
        return syncTime;
    }

    public void setSyncTime(String syncTime) {
        this.syncTime = syncTime;
    }

    public int getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(int businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public String getbISyncTime() {
        return bISyncTime;
    }

    public void setbISyncTime(String bISyncTime) {
        this.bISyncTime = bISyncTime;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(String updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public boolean isHasActive() {
        return hasActive;
    }

    public void setHasActive(boolean hasActive) {
        this.hasActive = hasActive;
    }

    public Long getInvitedUserId() {
        return invitedUserId;
    }

    public void setInvitedUserId(Long invitedUserId) {
        this.invitedUserId = invitedUserId;
    }

    public boolean isHasFirstCard() {
        return hasFirstCard;
    }

    public void setHasFirstCard(boolean hasFirstCard) {
        this.hasFirstCard = hasFirstCard;
    }

    public long getSourceMallId() {
        return sourceMallId;
    }

    public void setSourceMallId(long sourceMallId) {
        this.sourceMallId = sourceMallId;
    }

    public String getSourceMallName() {
        return sourceMallName;
    }

    public void setSourceMallName(String sourceMallName) {
        this.sourceMallName = sourceMallName;
    }
}
