package com.jd.mallcoo.service.inner.contract.v1.coupon.entity;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券核销消息队列通知实体
 */
@ApiModel("券核销消息队列通知实体")
public class UseNotifyInfo {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "卡券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type;

    @ApiModelProperty(value = "券投放渠道枚举", required = false)
    private int ChannelEnumValue;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "核销来源（1:猫管家 2：后台 3：口令核销 4 系统）", required = false)
    private int VerificationSource;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "核销商户名称", required = false)
    private String OperatorShopName;

    // Getters and Setters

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

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public int getChannelEnumValue() {
        return ChannelEnumValue;
    }

    public void setChannelEnumValue(int ChannelEnumValue) {
        this.ChannelEnumValue = ChannelEnumValue;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public int getVerificationSource() {
        return VerificationSource;
    }

    public void setVerificationSource(int VerificationSource) {
        this.VerificationSource = VerificationSource;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
    }

    public String getOperatorShopName() {
        return OperatorShopName;
    }

    public void setOperatorShopName(String OperatorShopName) {
        this.OperatorShopName = OperatorShopName;
    }
}
