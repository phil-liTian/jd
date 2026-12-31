package com.jd.mallcoo.pojo.info;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券生命周期表
 */
@Document(collection = "CouponLifeCycle")
public class CouponLifeCycle {

    /**
     * 自动增长列
     */
    @Id
    private String id;

    /**
     * 商场ID【所属商场】
     */
    @Field("MallID")
    private long mallID;

    /**
     * 操作商场ID【变更券生命的商场ID】
     */
    @Field("OperatMallID")
    private long operatMallID;

    /**
     * 操作商场名称【变更券生命的商场名称】
     * 注：核销时此列一定要传值
     */
    @Field("OperatMallName")
    private String operatMallName;

    /**
     * 集团ID【集团发券有值】
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 商户ID（没值是0）
     * 根据ChangeType来，比如核销时，此处是核销商户ID，撤销核销时，此处是核销方商户ID（即使撤销核销方是"商场"也一样）
     * 注：商户核销的券只能被此商户或此商场撤销核销，不能被其它商户撤销核销
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 操作方
     * 根据ChangeType来，比如核销时，此处是核销方，撤销核销时，此处是撤销核销方
     * 枚举类型转换为int
     */
    @Field("OperationType")
    private int operationType;

    /**
     * 卡券模板ID（券模块的券模板ID）
     */
    @JsonProperty("CVRID")
    @Field("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券ID（券中心券ID（CardVoucherInfo.ID））
     */
    @JsonProperty("CVIID")
    @Field("CVIID")
    private long cardVoucherInfoID;

    /**
     * 用户关联ID（比如微信OpenID,支付宝OpenID等）
     */
    @Field("UserRefID")
    private String userRefID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userID;

    /**
     * 之前的用户ID
     */
    @Field("UserIDOld")
    private long userIdOld;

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
     * 变更类型 领取/核销/过期/撤销核销/退回/冻结/删除
     * 枚举类型转换为int
     */
    @Field("ChangeType")
    private int changeType;

    /**
     * 变更时间
     */
    @Field("ChangeTime")
    private LocalDateTime changeTime;

    /**
     * 变更渠道
     * 枚举类型转换为int
     */
    @Field("ChangeChannel")
    private int changeChannel;

    /**
     * 变更人ID
     */
    @Field("ChangePeopleID")
    private long changePeopleID;

    /**
     * 变更人
     */
    @Field("ChangePeople")
    private String changePeople;

    /**
     * 变更平台 Web/IOS/Android
     * 枚举类型转换为int
     */
    @Field("ChangePlatform")
    private int changePlatform;

    /**
     * 构造函数
     */
    public CouponLifeCycle() {
        this.shopID = 0;
        this.operationType = 0; // Assuming OperationMethod.None is 0
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getOperatMallID() {
        return this.operatMallID;
    }

    public void setOperatMallID(long operatMallID) {
        this.operatMallID = operatMallID;
    }

    public String getOperatMallName() {
        return operatMallName;
    }

    public void setOperatMallName(String operatMallName) {
        this.operatMallName = operatMallName;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public int getOperationType() {
        return operationType;
    }

    public void setOperationType(int operationType) {
        this.operationType = operationType;
    }

    public long getCardVoucherRuleID() {
        return this.cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public long getCardVoucherInfoID() {
        return this.cardVoucherInfoID;
    }

    public void setCardVoucherInfoID(long cardVoucherInfoID) {
        this.cardVoucherInfoID = cardVoucherInfoID;
    }

    public String getUserRefID() {
        return this.userRefID;
    }

    public void setUserRefID(String userRefID) {
        this.userRefID = userRefID;
    }

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public long getUserIdOld() {
        return userIdOld;
    }

    public void setUserIdOld(long userIdOld) {
        this.userIdOld = userIdOld;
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

    public int getChangeType() {
        return changeType;
    }

    public void setChangeType(int changeType) {
        this.changeType = changeType;
    }

    public LocalDateTime getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        this.changeTime = changeTime;
    }

    public int getChangeChannel() {
        return changeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        this.changeChannel = changeChannel;
    }

    public long getChangePeopleID() {
        return this.changePeopleID;
    }

    public void setChangePeopleID(long changePeopleID) {
        this.changePeopleID = changePeopleID;
    }

    public String getChangePeople() {
        return changePeople;
    }

    public void setChangePeople(String changePeople) {
        this.changePeople = changePeople;
    }

    public int getChangePlatform() {
        return changePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        this.changePlatform = changePlatform;
    }
}
