package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 查询单券基本信息的接口
 */
@ApiModel("查询单券基本信息的接口")
public class QuerySingleCouponModel {

    @ApiModelProperty(value = "卡券ID", required = false)
    private long CardVoucherInfoID;

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "卡券模板名称", required = false)
    private String CardVoucherRuleName;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "验证码", required = false)
    private String VCode;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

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

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "用户名", required = false)
    private String UserName;

    @ApiModelProperty(value = "昵称", required = false)
    private String NickName;

    @ApiModelProperty(value = "状态（State枚举）", required = false)
    private int State;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "券有效期", required = false)
    private String CouponDesc;

    @ApiModelProperty(value = "使用时段", required = false)
    private String UsePartTime;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    public long getCardVoucherInfoID() {
        return CardVoucherInfoID;
    }

    public void setCardVoucherInfoID(long cardVoucherInfoID) {
        CardVoucherInfoID = cardVoucherInfoID;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public String getCardVoucherRuleName() {
        return CardVoucherRuleName;
    }

    public void setCardVoucherRuleName(String cardVoucherRuleName) {
        CardVoucherRuleName = cardVoucherRuleName;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String subtitle) {
        Subtitle = subtitle;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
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

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public int getState() {
        return State;
    }

    public void setState(int state) {
        State = state;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public String getCouponDesc() {
        return CouponDesc;
    }

    public void setCouponDesc(String couponDesc) {
        CouponDesc = couponDesc;
    }

    public String getUsePartTime() {
        return UsePartTime;
    }

    public void setUsePartTime(String usePartTime) {
        UsePartTime = usePartTime;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String useDesc) {
        UseDesc = useDesc;
    }
}
