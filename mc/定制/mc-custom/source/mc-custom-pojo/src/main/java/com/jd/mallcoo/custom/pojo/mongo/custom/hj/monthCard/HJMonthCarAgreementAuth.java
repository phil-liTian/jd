package com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 荟聚月租车购买协议授权记录
 * 记录用户在月租车购买时的协议授权信息
 */
@Document(collection = "HJMonthCarAgreementAuth")
public class HJMonthCarAgreementAuth extends BaseMallIdEntity {

    /**
     * 用户ID
     */
    @Field(value = "UserID")
    private Long userID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 授权时间
     */
    @Field(value = "AuthTime")
    private LocalDateTime authTime;

    /**
     * 用户昵称
     */
    @Field(value = "NickName")
    private String nickName;

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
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

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
}