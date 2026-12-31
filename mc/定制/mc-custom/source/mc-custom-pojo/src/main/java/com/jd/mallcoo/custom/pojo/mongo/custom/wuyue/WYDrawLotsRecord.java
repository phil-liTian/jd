package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveOrderCouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 渝北吾悦 预约抽签 参与记录
 */
@Document(collection = "WYDrawLotsRecord")
public class WYDrawLotsRecord extends BaseIDEntity {

    /**
     * 预约抽奖编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 用户头像
     */
    @Field(value = "Avatar")
    private String avatar;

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
     * 会员等级名称
     */
    @Field(value = "CardTitle")
    private String cardTitle;

    /**
     * 会员等级
     */
    @Field(value = "CardLevel")
    private Integer cardLevel;

    /**
     * 商品名称
     */
    @Field(value = "ItemTitle")
    private String itemTitle;

    /**
     * 商品ID
     */
    @Field(value = "ItemID")
    private long itemID;

    /**
     * 规格 名称
     */
    @Field(value = "SpecName")
    private String specName;

    /**
     * 规格ID
     */
    @Field(value = "SpecId")
    private String specId;

    /**
     * 支付积分
     */
    @Field(value = "PayBonus")
    private double payBonus;

    /**
     * 券相关信息
     */
    @Field(value = "CouponInfoModel")
    private ReceiveOrderCouponInfoModel couponInfoModel;

    /**
     * 白名单
     */
    @Field(value = "HasWhiteList")
    private Boolean hasWhiteList;

    /**
     * 申请时间/创建时间
     */
    @Field(value = "ApplyTime")
    private LocalDateTime applyTime;

    /**
     * 开奖时间
     */
    @Field(value = "DrawTime")
    private LocalDateTime drawTime;

    /**
     * 申请人/
     */
    @Field(value = "ApplyUser")
    private String applyUser;

    /**
     * 签号/抽奖商品 生成商品编号 1000000 起；作为mallid 来 生成签号；
     */
    @Field(value = "SignNo")
    private String signNo;

    /**
     * 是否中签
     */
    @Field(value = "HasWon")
    private boolean hasWon;
    /**
     * 中奖时间
     */
    @Field(value = "WonTime")
    private LocalDateTime wonTime;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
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

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getItemTitle() {
        return itemTitle;
    }

    public void setItemTitle(String itemTitle) {
        this.itemTitle = itemTitle;
    }

    public long getItemID() {
        return itemID;
    }

    public void setItemID(long itemID) {
        this.itemID = itemID;
    }

    public String getSpecName() {
        return specName;
    }

    public void setSpecName(String specName) {
        this.specName = specName;
    }

    public String getSpecId() {
        return specId;
    }

    public void setSpecId(String specId) {
        this.specId = specId;
    }

    public double getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(double payBonus) {
        this.payBonus = payBonus;
    }

    public ReceiveOrderCouponInfoModel getCouponInfoModel() {
        return couponInfoModel;
    }

    public void setCouponInfoModel(ReceiveOrderCouponInfoModel couponInfoModel) {
        this.couponInfoModel = couponInfoModel;
    }

    public Boolean getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Boolean hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public String getApplyUser() {
        return applyUser;
    }

    public void setApplyUser(String applyUser) {
        this.applyUser = applyUser;
    }

    public String getSignNo() {
        return signNo;
    }

    public void setSignNo(String signNo) {
        this.signNo = signNo;
    }

    public boolean isHasWon() {
        return hasWon;
    }

    public void setHasWon(boolean hasWon) {
        this.hasWon = hasWon;
    }

    public LocalDateTime getWonTime() {
        return wonTime;
    }

    public void setWonTime(LocalDateTime wonTime) {
        this.wonTime = wonTime;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public LocalDateTime getDrawTime() {
        return drawTime;
    }

    public void setDrawTime(LocalDateTime drawTime) {
        this.drawTime = drawTime;
    }
}
