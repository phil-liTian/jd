package com.jd.mallcoo.custom.mpcore.client.coupon.dto;

import org.apache.kafka.common.protocol.types.Field;

public class QuerySingleCouponModel {

    //
    // 摘要:
    //     卡券ID
    public long CardVoucherInfoID;

    //
    // 摘要:
    //     卡券模板ID
    public long CardVoucherRuleID;

    //
    // 摘要:
    //     卡券模板名称
    public String CardVoucherRuleName;

    //
    // 摘要:
    //     副标题
    public String Subtitle;

    //
    // 摘要:
    //     卡券类型
    public int Type;

    //
    // 摘要:
    //     验证码
    public String VCode;

    //
    // 摘要:
    //     手机号码
    public String Mobile;

    //
    // 摘要:
    //     核销商户ID
    public long OperatorShopID;

    //
    // 摘要:
    //     核销商户名称
    public String OperatorShopName;

    //
    // 摘要:
    //     核销商场ID
    public long OperatorMallID;

    //
    // 摘要:
    //     核销商场名称
    public String OperatorMallName;

    //
    // 摘要:
    //     核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
    public long OperatorID;

    //
    // 摘要:
    //     核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
    public String OperatorName;

    //
    // 摘要:
    //     核销时间
    public String OperatorTime;

    //
    // 摘要:
    //     使用状态（单券状态）
    public int UseState;

    //
    // 摘要:
    //     用户ID
    public long UserID;

    //
    // 摘要:
    //     用户名
    public String UserName;

    //
    // 摘要:
    //     昵称
    public String NickName;

    //
    // 摘要:
    //     状态
    public int State;

    //
    // 摘要:
    //     简介
    public String Desc;

    //
    // 摘要:
    //     核销方（1:不用核销 2：商场 3：商家）
    public int Verification;

    //
    // 摘要:
    //     券有效期
    public String CouponDesc;

    //
    // 摘要:
    //     使用时段
    public String UsePartTime;

    //
    // 摘要:
    //     使用须知
    public String UseDesc;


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

    public void setVCode(String VCode) {
        this.VCode = VCode;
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

    public String getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(String operatorTime) {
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
