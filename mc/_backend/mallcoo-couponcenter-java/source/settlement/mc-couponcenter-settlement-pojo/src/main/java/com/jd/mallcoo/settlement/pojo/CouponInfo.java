package com.jd.mallcoo.settlement.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class CouponInfo {
    /**
     * 主键ID
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 券ID
     */
    @Field("CouponID")
    private long couponID;

    /**
     * 券码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @Field("CCRuleID")
    private long cCRuleID;

    // 操作相关信息
    /**
     * 核销时间
     */
    @Field("OperatorTime")
    private LocalDateTime operatorTime;

    /**
     * 核销名称
     */
    @Field("OperatorName")
    private String operatorName;

    /**
     * 核销商户名称
     */
    @Field("OperatorShopName")
    private String operatorShopName;

    /**
     * 核销商户ID
     */
    @Field("OperatorShopID")
    private long operatorShopID;

    /**
     * 核销商场名称
     */
    @Field("OperatorMallName")
    private String operatorMallName;

    /**
     * 核销商场ID
     */
    @Field("OperatorMallID")
    private long operatorMallID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userID;

    /**
     * 券启用时间
     */
    @Field("EnableTime")
    private LocalDateTime enableTime;

    /**
     * 第三方ID
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称
     */
    @Field("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 事务ID
     */
    @Field("BussinessID")
    private String bussinessID;

    /**
     * 投放ID
     */
    @Field("PICID")
    private long picId;

    /**
     * 结算状态（枚举类型转换为int类型枚举）
     */
    @Field("SettlementStatus")
    private int settlementStatus;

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

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getCouponID() {
        return this.couponID;
    }

    public void setCouponID(long couponID) {
        this.couponID = couponID;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public long getCCRuleID() {
        return this.cCRuleID;
    }

    public void setCCRuleID(long cCRuleID) {
        this.cCRuleID = cCRuleID;
    }

    public LocalDateTime getOperatorTime() {
        return operatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.operatorTime = operatorTime;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public String getOperatorShopName() {
        return operatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        this.operatorShopName = operatorShopName;
    }

    public long getOperatorShopID() {
        return this.operatorShopID;
    }

    public void setOperatorShopID(long operatorShopID) {
        this.operatorShopID = operatorShopID;
    }

    public String getOperatorMallName() {
        return operatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        this.operatorMallName = operatorMallName;
    }

    public long getOperatorMallID() {
        return this.operatorMallID;
    }

    public void setOperatorMallID(long operatorMallID) {
        this.operatorMallID = operatorMallID;
    }

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public String getThirdPartyID() {
        return this.thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public String getBussinessID() {
        return this.bussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.bussinessID = bussinessID;
    }

    public long getPICID() {
        return picId;
    }

    public void setPICID(long picId) {
        this.picId = picId;
    }

    public int getSettlementStatus() {
        return settlementStatus;
    }

    public void setSettlementStatus(int settlementStatus) {
        this.settlementStatus = settlementStatus;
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
}
