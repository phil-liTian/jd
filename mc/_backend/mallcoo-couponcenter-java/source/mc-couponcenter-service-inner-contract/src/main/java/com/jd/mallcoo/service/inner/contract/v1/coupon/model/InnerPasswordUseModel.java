package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

@ApiModel("内部密码使用模型")
public class InnerPasswordUseModel {
    /**
     * 核销来源
     * 枚举值说明：CouponChangeChannelV2
     */
    @ApiModelProperty(value = "核销来源", required = false)
    private int VerificationSource;

    /**
     * 核销商户ID
     */
    @ApiModelProperty(value = "核销商户ID", required = false)
    private long OperatorShopID;

    /**
     * 核销商户名称
     */
    @ApiModelProperty(value = "核销商户名称", required = false)
    private String OperatorShopName;

    /**
     * 核销商场ID
     */
    @ApiModelProperty(value = "核销商场ID", required = false)
    private long OperatorMallID;

    /**
     * 核销商场名称
     */
    @ApiModelProperty(value = "核销商场名称", required = false)
    private String OperatorMallName;

    /**
     * 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    @ApiModelProperty(value = "核销人ID", required = false)
    private long OperatorID;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @ApiModelProperty(value = "核销人名称", required = false)
    private String OperatorName;

    /**
     * 核销时间
     */
    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    /**
     * 使用状态（单券状态）
     * 枚举值说明：UseCouponState
     */
    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private int UseState;

    // Getters and Setters

    public int getVerificationSource() {
        return VerificationSource;
    }

    public void setVerificationSource(int VerificationSource) {
        this.VerificationSource = VerificationSource;
    }

    public long getOperatorShopID() {
        return OperatorShopID;
    }

    public void setOperatorShopID(long OperatorShopID) {
        this.OperatorShopID = OperatorShopID;
    }

    public String getOperatorShopName() {
        return OperatorShopName;
    }

    public void setOperatorShopName(String OperatorShopName) {
        this.OperatorShopName = OperatorShopName;
    }

    public long getOperatorMallID() {
        return OperatorMallID;
    }

    public void setOperatorMallID(long OperatorMallID) {
        this.OperatorMallID = OperatorMallID;
    }

    public String getOperatorMallName() {
        return OperatorMallName;
    }

    public void setOperatorMallName(String OperatorMallName) {
        this.OperatorMallName = OperatorMallName;
    }

    public long getOperatorID() {
        return OperatorID;
    }

    public void setOperatorID(long OperatorID) {
        this.OperatorID = OperatorID;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String OperatorName) {
        this.OperatorName = OperatorName;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int UseState) {
        this.UseState = UseState;
    }
}
