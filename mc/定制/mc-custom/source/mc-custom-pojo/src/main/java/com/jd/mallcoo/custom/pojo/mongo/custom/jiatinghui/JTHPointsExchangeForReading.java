package com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 嘉亭荟 兑换品读记录
 */
@Document(collection = "JTHPointsExchangeForReading")
public class JTHPointsExchangeForReading extends BaseIDEntity {

    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 猫酷会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 积分值
     */
    @Field(value = "Bonus")
    private Double bonus;


    @Field(value = "RefID")
    private String refID;

    /**
     * 状态
     * 0：None
     * 1：兑换成功
     * 2: 兑换失败
     */
    @Field(value = "Status")
    private int status;


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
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

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
