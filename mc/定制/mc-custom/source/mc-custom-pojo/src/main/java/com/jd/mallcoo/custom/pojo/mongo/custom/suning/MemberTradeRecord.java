package com.jd.mallcoo.custom.pojo.mongo.custom.suning;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 15:38
 * @desc : 会员消费记录
 */
@Document("MemberTradeRecord")
public class MemberTradeRecord extends BaseIDEntity {

    /**
     * 商场
     */
    private String mallName;

    /**
     * 记录单号
     */
    private String recordNo;

    /**
     * 交易状态 0：交易中  1：交易完成  2:已退款 -1:已关闭
     */
    private Integer tradeStatus = 0;

    /**
     * 是否可以直接退款
     */
    private Boolean canDirectRefund = false;

    //region 会员信息
    /**
     * 用户ID
     */
    private long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 用户名
     */
    private String userName;

    /**
     * 卡号
     */
    private String cardNo;
    //endregion

    //region 消费信息

    /**
     * 猫酷关联业务单号
     */
    private String mcRefId;

    /**
     * 商户id
     */
    private long shopId;

    /**
     * 商户Code
     */
    private String shopCode;

    /**
     * 第三方商户Code
     */
    private String devShopID;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 支付金额 =支付金额+优惠金额
     */
    private double payAmount;

    /**
     * 总金额
     */
    private double totalAmount;

    /**
     * 消费积分
     */
    private double bonus;

    /**
     * 消费时间
     */
    private LocalDateTime tradeTime;
    //endregion

    //region 核销券信息
    /**
     * 核销券信息
     */
    private List<VerifyCoupon> coupons;
    //endregion

    private String reason;

    /**
     * 消费渠道
     */
    private Integer consBonusOrigin;


    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getDevShopID() {
        return devShopID;
    }

    public void setDevShopID(String devShopID) {
        this.devShopID = devShopID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(double payAmount) {
        this.payAmount = payAmount;
    }

    public double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public List<VerifyCoupon> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<VerifyCoupon> coupons) {
        this.coupons = coupons;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Integer getTradeStatus() {
        return tradeStatus;
    }

    public void setTradeStatus(Integer tradeStatus) {
        this.tradeStatus = tradeStatus;
    }

    public Boolean getCanDirectRefund() {
        return canDirectRefund;
    }

    public void setCanDirectRefund(Boolean canDirectRefund) {
        this.canDirectRefund = canDirectRefund;
    }

    public String getMcRefId() {
        return mcRefId;
    }

    public void setMcRefId(String mcRefId) {
        this.mcRefId = mcRefId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
