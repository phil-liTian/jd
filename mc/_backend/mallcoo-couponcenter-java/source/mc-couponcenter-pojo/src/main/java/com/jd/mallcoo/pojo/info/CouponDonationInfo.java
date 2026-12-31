package com.jd.mallcoo.pojo.info;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券转赠记录信息表
 */
@Document(collection = "CouponDonationInfo")
public class CouponDonationInfo {

    /**
     * 主键ID
     */
    @Id
    private String id;

    /**
     * 转赠标识号（全表唯一，GUID）
     */
    @Field("DonationNo")
    private String donationNo;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 券模板ID[CardVoucherInfo.CVRID]
     */
    @Field("CVRID")
    private long cvrid;

    /**
     * 券ID[CardVoucherInfo.ID]
     */
    @Field("CVIID")
    private long cviid;

    /**
     * 卡券类型[CardVoucherInfo.Type]
     * 枚举类型转换为int
     */
    @Field("Type")
    private int type;

    // 用户相关信息

    // 赠与人
    /**
     * 赠与人UID
     */
    @Field("BestowUserID")
    private long bestowUserID;

    /**
     * 赠与人姓名[CardVoucherInfo.UserName]
     */
    @Field("BestowName")
    private String bestowName;

    /**
     * 赠与人手机号[CardVoucherInfo.Mobile]
     */
    @Field("BestowMobile")
    private String bestowMobile;

    // 受赠人
    /**
     * 受赠人UID
     */
    @Field("AcceptUserID")
    private long acceptUserID;

    /**
     * 受赠人姓名
     */
    @Field("AcceptName")
    private String acceptName;

    /**
     * 受赠人手机号
     */
    @Field("AcceptMobile")
    private String acceptMobile;

    /**
     * 受赠领取时间
     */
    @Field("AcceptTime")
    private LocalDateTime acceptTime;

    /**
     * 转赠状态
     * 枚举类型转换为int
     */
    @Field("DonationState")
    private int donationState;

    /**
     * 券平台类别（1：猫酷券）
     */
    @Field("PlatformType")
    private int platformType;

    // 层级
    /**
     * 集团ID【集团券有值】
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【集团券有值】
     */
    @Field("GroupRuleID")
    private long groupRuleID;

    /**
     * 券所属层级
     * 枚举类型转换为int
     */
    @Field("LevelType")
    private int levelType;

    /**
     * 券层级创建类别【冗余券】
     * 枚举类型转换为int
     */
    @Field("CreateLevelType")
    private int createLevelType;

    // 基础属性
    /**
     * 状态
     * 枚举类型转换为int
     */
    @Field("State")
    private int state;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
     */
    @Field("CancelTypeList")
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述
     */
    @Field("CancelDesc")
    private String cancelDesc;

    /**
     * 构造函数
     */
    public CouponDonationInfo() {
        this.state = 3; // Assuming State.Normal is 0
        this.createTime = LocalDateTime.now();
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getDonationNo() {
        return donationNo;
    }

    public void setDonationNo(String donationNo) {
        this.donationNo = donationNo;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getCVRID() {
        return cvrid;
    }

    public void setCVRID(long cvrid) {
        this.cvrid = cvrid;
    }

    public long getCVIID() {
        return cviid;
    }

    public void setCVIID(long cviid) {
        this.cviid = cviid;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getBestowUserID() {
        return this.bestowUserID;
    }

    public void setBestowUserID(long bestowUserID) {
        this.bestowUserID = bestowUserID;
    }

    public String getBestowName() {
        return bestowName;
    }

    public void setBestowName(String bestowName) {
        this.bestowName = bestowName;
    }

    public String getBestowMobile() {
        return bestowMobile;
    }

    public void setBestowMobile(String bestowMobile) {
        this.bestowMobile = bestowMobile;
    }

    public long getAcceptUserID() {
        return this.acceptUserID;
    }

    public void setAcceptUserID(long acceptUserID) {
        this.acceptUserID = acceptUserID;
    }

    public String getAcceptName() {
        return acceptName;
    }

    public void setAcceptName(String acceptName) {
        this.acceptName = acceptName;
    }

    public String getAcceptMobile() {
        return acceptMobile;
    }

    public void setAcceptMobile(String acceptMobile) {
        this.acceptMobile = acceptMobile;
    }

    public LocalDateTime getAcceptTime() {
        return acceptTime;
    }

    public void setAcceptTime(LocalDateTime acceptTime) {
        this.acceptTime = acceptTime;
    }

    public int getDonationState() {
        return donationState;
    }

    public void setDonationState(int donationState) {
        this.donationState = donationState;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getGroupRuleID() {
        return this.groupRuleID;
    }

    public void setGroupRuleID(long groupRuleID) {
        this.groupRuleID = groupRuleID;
    }

    public int getLevelType() {
        return levelType;
    }

    public void setLevelType(int levelType) {
        this.levelType = levelType;
    }

    public int getCreateLevelType() {
        return createLevelType;
    }

    public void setCreateLevelType(int createLevelType) {
        this.createLevelType = createLevelType;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public List<Integer> getCancelTypeList() {
        return cancelTypeList;
    }

    public void setCancelTypeList(List<Integer> cancelTypeList) {
        this.cancelTypeList = cancelTypeList;
    }

    public String getCancelDesc() {
        return cancelDesc;
    }

    public void setCancelDesc(String cancelDesc) {
        this.cancelDesc = cancelDesc;
    }
}
