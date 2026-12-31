package com.jd.mallcoo.service.contract.dto.v1.custom.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 券信息
 */
@ApiModel("券信息")
public class GetCouponListByRule_Out {

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券中心模板ID", required = false)
    private long RuleID;

    @ApiModelProperty(value = "券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "卡券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "第三方ID【一级渠道ID】", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "第三方名称【一级渠道名称】", required = false)
    private String ThirdPartyName;

    @ApiModelProperty(value = "发券业务枚举（CouponChangeChannelV2枚举）", required = false)
    private int SendChannel;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "会员号", required = false)
    private String CardNo;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）（CouponChangeChannelV2枚举）", required = false)
    private int VerificationSource;

    @ApiModelProperty(value = "核销商户ID", required = false)
    private long OperatorShopID;

    @ApiModelProperty(value = "核销商户名称", required = false)
    private String OperatorShopName;

    @ApiModelProperty(value = "核销商场ID", required = false)
    private long OperatorMallID;

    @ApiModelProperty(value = "核销商场名称", required = false)
    private String OperatorMallName;

    @ApiModelProperty(value = "核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】", required = false)
    private long OperatorID;

    @ApiModelProperty(value = "核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】", required = false)
    private String OperatorName;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "验证码（当前正在使用的验证码）", required = false)
    private String VCode;

    @ApiModelProperty(value = "发券时间", required = false)
    private LocalDateTime SendTime;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    @ApiModelProperty(value = "状态（State枚举）", required = false)
    private int State;

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long ruleID) {
        RuleID = ruleID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        ThirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        ThirdPartyName = thirdPartyName;
    }

    public int getSendChannel() {
        return SendChannel;
    }

    public void setSendChannel(int sendChannel) {
        SendChannel = sendChannel;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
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

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public int getVerificationSource() {
        return VerificationSource;
    }

    public void setVerificationSource(int verificationSource) {
        VerificationSource = verificationSource;
    }

    public long getOperatorShopID() {
        return OperatorShopID;
    }

    public void setOperatorShopID(long operatorShopID) {
        OperatorShopID = operatorShopID;
    }

    public String getOperatorShopName() {
        return OperatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        OperatorShopName = operatorShopName;
    }

    public long getOperatorMallID() {
        return OperatorMallID;
    }

    public void setOperatorMallID(long operatorMallID) {
        OperatorMallID = operatorMallID;
    }

    public String getOperatorMallName() {
        return OperatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        OperatorMallName = operatorMallName;
    }

    public long getOperatorID() {
        return OperatorID;
    }

    public void setOperatorID(long operatorID) {
        OperatorID = operatorID;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String operatorName) {
        OperatorName = operatorName;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        EnableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        OverdueTime = overdueTime;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public LocalDateTime getSendTime() {
        return SendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        SendTime = sendTime;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public int getState() {
        return State;
    }

    public void setState(int state) {
        State = state;
    }
}
