package com.jd.mallcoo.custom.mp.contract.response.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class WYDrawLotsRecordResponse {

    @ApiModelProperty(value = "预约抽奖编号")
    @ExcelAttribute(order = 1, headerName = "预约抽奖编号")
    private String recordNo;

    @ApiModelProperty(value = "用户头像")
    private String avatar;

    @ApiModelProperty(value = "用户id")
    @ExcelAttribute(order = 2, headerName = "用户id")
    private long userID;

    @ApiModelProperty(value = "用户名称")
    @ExcelAttribute(order = 3, headerName = "用户名称")
    private String userName;

    @ApiModelProperty(value = "手机号")
    @ExcelAttribute(order = 4, headerName = "手机号")
    private String mobile;

    @ApiModelProperty(value = "会员等级名称")
    @ExcelAttribute(order = 5, headerName = "会员等级名称")
    private String cardTitle;

    @ApiModelProperty(value = "会员等级")
    private Integer cardLevel;

    @ApiModelProperty(value = "商品名称")
    @ExcelAttribute(order = 6, headerName = "商品名称")
    private String itemTitle;

    @ApiModelProperty(value = "商品ID")
    private long itemID;

  
    @ApiModelProperty(value = "规格 名称")
    @ExcelAttribute(order = 7, headerName = "规格")
    private String specName;

  
    @ApiModelProperty(value = "规格ID")
    private String specId;

    @ApiModelProperty(value = "支付积分")
    @ExcelAttribute(order = 8, headerName = "支付积分")
    private double payBonus;

 
    @ApiModelProperty(value = "白名单")
    private Boolean hasWhiteList;

    @ApiModelProperty(value = "白名单")
    @ExcelAttribute(order = 9, headerName = "白名单")
    private String hasWhiteListStr;


    @ApiModelProperty(value = "申请时间/创建时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelAttribute(order = 10, headerName = "申请时间")
    private LocalDateTime applyTime;

 
    @ApiModelProperty(value = "申请人/")
    @ExcelAttribute(order = 11, headerName = "申请人")
    private String applyUser;

    /**
     * 签号/抽奖商品 生成商品编号 1000000 起；作为mallid 来 生成签号；
     */
    @ApiModelProperty(value = "签号")
    @ExcelAttribute(order = 12, headerName = "签号")
    private String signNo;

 
    @ApiModelProperty(value = "是否中签")
    private boolean hasWon;

    @ApiModelProperty(value = "中奖时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelAttribute(order = 13, headerName = "中签时间")
    private LocalDateTime wonTime;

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

    public Boolean getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Boolean hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }

    public String getHasWhiteListStr() {
        return hasWhiteListStr;
    }

    public void setHasWhiteListStr(String hasWhiteListStr) {
        this.hasWhiteListStr = hasWhiteListStr;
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
}
