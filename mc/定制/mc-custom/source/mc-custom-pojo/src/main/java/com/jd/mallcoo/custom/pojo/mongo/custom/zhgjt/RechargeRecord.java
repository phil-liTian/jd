package com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 充值记录实体类
 * @author liuxiaoqing45
 * @date 2026-03-19
 */
@Document(collection = "ZHGJTRechargeRecord")
public class RechargeRecord extends BaseIDEntity {
    /**
     * 充值订单号
     */
    @Field("RechargeOrderNo")
    private String rechargeOrderNo;

    /**
     * 充值日期
     */
    @Field("RechargeDate")
    private LocalDateTime rechargeDate;

    /**
     * 充值金额
     */
    @Field("RechargeAmount")
    private String rechargeAmount;

    /**
     * 到账金额
     */
    @Field("ActualAmount")
    private String actualAmount;

    /**
     * 充值用户名称
     */
    @Field("UserName")
    private String userName;

    /**
     * 充值用户手机号
     */
    @Field("UserMobile")
    private String userMobile;
    /**
     * 用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
    public String getRechargeOrderNo() {
        return rechargeOrderNo;
    }

    public void setRechargeOrderNo(String rechargeOrderNo) {
        this.rechargeOrderNo = rechargeOrderNo;
    }

    public LocalDateTime getRechargeDate() {
        return rechargeDate;
    }

    public void setRechargeDate(LocalDateTime rechargeDate) {
        this.rechargeDate = rechargeDate;
    }

    public String getRechargeAmount() {
        return rechargeAmount;
    }

    public void setRechargeAmount(String rechargeAmount) {
        this.rechargeAmount = rechargeAmount;
    }

    public String getActualAmount() {
        return actualAmount;
    }

    public void setActualAmount(String actualAmount) {
        this.actualAmount = actualAmount;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }
}