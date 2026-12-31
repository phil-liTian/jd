package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 渝北吾悦小程序潮物 申请记录
 */
@Document(collection = "WYBestTradingRecord")
public class WYBestTradingRecord extends BaseIDEntity {

    /**
     * 潮物ID
     */
    @Field(value = "BestTradingID")
    private long bestTradingID;

    /**
     * 潮物 标题
     */
    @Field(value = "BestTradingTitle")
    private String bestTradingTitle ;

    /**
     * 用户id
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 用户名称
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 预约到店时间
     */
    @Field(value = "ArrivalTime")
    private LocalDateTime arrivalTime;

    /**
     * 备注
     */
    @Field(value = "Remark")
    private String remark;

    public long getBestTradingID() {
        return bestTradingID;
    }

    public void setBestTradingID(long bestTradingID) {
        this.bestTradingID = bestTradingID;
    }

    public String getBestTradingTitle() {
        return bestTradingTitle;
    }

    public void setBestTradingTitle(String bestTradingTitle) {
        this.bestTradingTitle = bestTradingTitle;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getArrivalTime() {
        return arrivalTime;
    }

    public void setArrivalTime(LocalDateTime arrivalTime) {
        this.arrivalTime = arrivalTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
