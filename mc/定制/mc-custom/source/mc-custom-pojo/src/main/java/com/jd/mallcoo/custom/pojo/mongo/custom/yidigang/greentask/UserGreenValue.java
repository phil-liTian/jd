package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "UserGreenValue")
@AutoRepository
public class UserGreenValue extends BusinessLongEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    @Field("UserName")
    private String userName;
    @Field("Mobile")
    private String mobile;
    @Field("CardNo")
    private String cardNo;
    @Field("Avatar")
    private String avatar;

    /**
     * 当前可用的绿意值
     */
    @Field("Value")
    private Long value;

    /**
     * 累计的绿意值
     */
    @Field("CumulativelyValue")
    private Long cumulativelyValue;

    /**
     * 自然月累计的绿意值
     */
    @Field("MonthCumulativelyValue")
    private Long monthCumulativelyValue;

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

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Long getMonthCumulativelyValue() {
        return monthCumulativelyValue;
    }

    public void setMonthCumulativelyValue(Long monthCumulativelyValue) {
        this.monthCumulativelyValue = monthCumulativelyValue;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getValue() {
        return value;
    }

    public void setValue(Long value) {
        this.value = value;
    }

    public Long getCumulativelyValue() {
        return cumulativelyValue;
    }

    public void setCumulativelyValue(Long cumulativelyValue) {
        this.cumulativelyValue = cumulativelyValue;
    }
}
