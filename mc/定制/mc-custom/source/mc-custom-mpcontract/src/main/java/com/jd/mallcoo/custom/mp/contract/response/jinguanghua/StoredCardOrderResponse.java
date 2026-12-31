package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV2;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

public class StoredCardOrderResponse {

    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
    /**
     * 储值卡活动 ID（JGHStoredValueCard 表ID）
     */
    @ApiModelProperty(value = "储值卡活动ID")
    @ExcelAttribute(order = 0, headerName = "储值卡活动ID")
    private long cardActivityID;

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    @ApiModelProperty(value = "储值卡订单编号")
    @ExcelAttribute(order = 1, headerName = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "交易单号")
    @ExcelAttribute(order = 2, headerName = "交易单号")
    private String payOrderID;

    @ApiModelProperty(value = "UserID")
    private long userID;

    @ApiModelProperty(value = "会员手机号")
    @ExcelAttribute(order = 3, headerName = "会员手机号")
    private String mobile;

    @ApiModelProperty(value = "会员购卡等级")
    @ExcelAttribute(order = 4, headerName = "会员购卡等级")
    private String cardTitle;
    
    @ApiModelProperty(value = "购买卡面额")
    @ExcelAttribute(order = 5, headerName = "购买卡面额")
    private String displayAmount;

    @ApiModelProperty(value = "张数")
    @ExcelAttribute(order = 6, headerName = "张数")
    private Integer num;

    @ApiModelProperty(value = "实付金额")
    @ExcelAttribute(order = 8, headerName = "实付金额")
    private Double payAmount;

    @ApiModelProperty(value = "支付方式")
    private Integer payChannel;

    @ApiModelProperty(value = "支付方式")
    private Integer payChannelStr;

    @ApiModelProperty(value = "支付时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelAttribute(order = 10, headerName = "支付时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime payTime;


    /**
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "超时取消"
     * 2, "缴费失败"
     * 3, "缴费成功"
     * 4, "缴费成功，制卡失败" （退款状态 只针对缴费成功 制卡失败，自动退款）
     * 5, "退款成功"
     * 6, "退款失败"
     */
    @ApiModelProperty(value = "支付状态")
    private Integer orderStatus;

    @ApiModelProperty(value = "支付状态")
    @ExcelAttribute(order = 11, headerName = "支付状态")
    private String orderStatusStr;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    private LocalDateTime createTime;

    /**
     * 购卡信息
     */
    private List<StoreCardModel> cardInfoList;

    @ApiModelProperty(value = "储值卡卡号")
    @ExcelAttribute(order = 7, headerName = "储值卡卡号")
    private String storeCardCodes;

    /**
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
     */
    @ApiModelProperty(value = "储值卡类型* 0: 现金购买  * 1: 积分购买")
    private int cardType;
    @ExcelAttribute(order = 9, headerName = "储值卡类型")
    private String cardTypeStr;

    /**
     * 适用商户ID
     */
    @ApiModelProperty(value = "适用商户ID")
    private List<ShopInfoV2> shopInfoList;

    public List<ShopInfoV2> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV2> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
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

    public String getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(String displayAmount) {
        this.displayAmount = displayAmount;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public Double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(Double payAmount) {
        this.payAmount = payAmount;
    }

    public Integer getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(Integer payChannel) {
        this.payChannel = payChannel;
    }

    public Integer getPayChannelStr() {
        return payChannelStr;
    }

    public void setPayChannelStr(Integer payChannelStr) {
        this.payChannelStr = payChannelStr;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        String orderStatusStr = "";
        switch(orderStatus){
            case 0:
                orderStatusStr = "待支付";
                break;
            case 3:
                orderStatusStr = "支付成功";
                break;
            case 4:
                orderStatusStr = "制卡中";//""制卡失败";
                break;
            case 1:
            case 2:
            case 5:
            case 6:
                orderStatusStr = "已取消";
                break;
        }
        this.orderStatusStr = orderStatusStr;
        this.orderStatus = orderStatus;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public List<StoreCardModel> getCardInfoList() {
        return cardInfoList;
    }

    public void setCardInfoList(List<StoreCardModel> cardInfoList) {
        this.cardInfoList = cardInfoList;
        if(cardInfoList!=null&&cardInfoList.size()>0){
            this.storeCardCodes = cardInfoList.stream().map(e->e.getStoreCardNo()).collect(Collectors.joining("</br>"));
        }
    }

    public String getStoreCardCodes() {
        return this.storeCardCodes;
    }

    public void setStoreCardCodes(String storeCardCodes) {
        this.storeCardCodes = storeCardCodes;
    }

    public int getCardType() {
        return cardType;
    }

    public void setCardType(int cardType) {
        String cardTypeStr = "";
        switch(cardType){
            case 0:
                cardTypeStr = "现金购买";
                break;
            case 1:
                cardTypeStr = "积分购买";
                break;
            default:
                break;
        }
        this.cardTypeStr = cardTypeStr;
        this.cardType = cardType;
    }

    public String getCardTypeStr() {
        return cardTypeStr;
    }

    public void setCardTypeStr(String cardTypeStr) {
        this.cardTypeStr = cardTypeStr;
    }


    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }
}
