package com.jd.mallcoo.custom.pojo.mongo.custom.xgll;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 15:18
 * @desc : 积分与第三方积分兑换记录
 */
@Document(collection = "ExchangePointsRecord")
public class ExchangePointsRecord extends BaseMallIdEntity {

    /**
     * 兑换单号
     */
    @Field(value = "ExchangeNo")
    private String exchangeNo;

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 目标系统用户ID
     */
    @Field(value = "DestUserId")
    private String destUserId;

    /**
     * 原始积分
     */
    @Field(value = "OriginPoints")
    private long originPoints;

    /**
     * 目标积分
     */
    @Field(value = "DestPoints")
    private long destPoints;

    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;

    /**
     * 兑换状态 0:兑换中 1:兑换成功 -1:兑换失败
     */
    @Field(value = "Status")
    private int status;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getExchangeNo() {
        return exchangeNo;
    }

    public void setExchangeNo(String exchangeNo) {
        this.exchangeNo = exchangeNo;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getDestUserId() {
        return destUserId;
    }

    public void setDestUserId(String destUserId) {
        this.destUserId = destUserId;
    }

    public long getOriginPoints() {
        return originPoints;
    }

    public void setOriginPoints(long originPoints) {
        this.originPoints = originPoints;
    }

    public long getDestPoints() {
        return destPoints;
    }

    public void setDestPoints(long destPoints) {
        this.destPoints = destPoints;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

}
