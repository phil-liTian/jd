package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 帮车牌数据表
 */
@Document(value = "BindCarInfo")
public class EXTHJBindCarInfo extends BaseStringEntity {

    @Field(value = "IsSync")
    private boolean isSync;

    @Field(value = "MallID")
    private long mallID;

    @Field(value = "UID")
    private long userID;

    @Field(value = "UserName")
    private String userName;

    @Field(value = "Mobile")
    private String mobile;

    @Field(value = "CardID")
    private String cardID;

    @Field(value = "CardNo")
    private String cardNo;

    @Field(value = "PlateNo")
    private String plateNo;

    @Field(value = "AuthChannel")
    private int authChannel;

//    @Field(value = "AuthChannelList")
//    private String authChannelList;

    @Field(value = "Status")
    private int status;

    @Field(value = "UnBindType")
    private int unBindType;

    @Field(value = "Reason")
    private String reason;

    @Field(value = "CreateTime")
    private LocalDateTime createTime;

    @Field(value = "UpdateTime")
    private LocalDateTime updateTime;

    @Field(value = "UpdatorID")
    private long updatorID;

    @Field(value = "Updator")
    private String updator;

    @Field(value = "AuthApplyId")
    private String authApplyId;

    @Field(value = "CarInputType")
    private int carInputType;

    public boolean isSync() {
        return isSync;
    }

    public void setSync(boolean sync) {
        isSync = sync;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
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

    public String getCardID() {
        return cardID;
    }

    public void setCardID(String cardID) {
        this.cardID = cardID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public int getAuthChannel() {
        return authChannel;
    }

    public void setAuthChannel(int authChannel) {
        this.authChannel = authChannel;
    }

//    public String getAuthChannelList() {
//        return authChannelList;
//    }
//
//    public void setAuthChannelList(String authChannelList) {
//        this.authChannelList = authChannelList;
//    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getUnBindType() {
        return unBindType;
    }

    public void setUnBindType(int unBindType) {
        this.unBindType = unBindType;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(long updatorID) {
        this.updatorID = updatorID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public String getAuthApplyId() {
        return authApplyId;
    }

    public void setAuthApplyId(String authApplyId) {
        this.authApplyId = authApplyId;
    }

    public int getCarInputType() {
        return carInputType;
    }

    public void setCarInputType(int carInputType) {
        this.carInputType = carInputType;
    }
}
