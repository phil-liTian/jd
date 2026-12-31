package com.jd.mallcoo.custom.mp.contract.response.gh;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class GetOrderListRes extends BaseDto {

    @ApiModelProperty(value = "订单编号")
    @ExcelProperty("订单编号")
    private String orderNo;

    @ApiModelProperty(value = "票务系统 - 订单编号")
    @ExcelProperty("票务系统编号")
    private String refOrderNo;

    @ApiModelProperty(value = "产品编码")
    @ExcelProperty("产品编码")
    private String productCode;

    @ApiModelProperty(value = "游玩日期")
    @ExcelProperty("游玩日期")
    private String useDate;

    @ApiModelProperty(value = "场次名称")
    @ExcelProperty("场次名称")
    private String dayPartName;

    @ApiModelProperty(value = "场次开始时间(分时产品必传)")
    @ExcelProperty("场次开始时间")
    private String dayPartStartTime;

    @ApiModelProperty(value = "场次结束时间(分时产品必传)")
    @ExcelProperty("场次结束时间")
    private String dayPartEndTime;

    @ApiModelProperty(value = "预订数量")
    @ExcelProperty("预订数量")
    private int quantity;

    @ApiModelProperty(value = "结算价")
    @ExcelProperty("结算价")
    private double settlePrice;

    @ApiModelProperty(value = "建议售价")
    @ExcelProperty("建议售价")
    private double suggestPrice;

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private long userID;

    @ApiModelProperty(value = "昵称")
    @ExcelProperty("昵称")
    private String nickName;

    @ApiModelProperty(value = "猫酷会员卡号")
    @ExcelProperty("猫酷会员卡号")
    private String cardNo;

    @ApiModelProperty(value = "会员手机号")
    @ExcelProperty("会员手机号")
    private String mobile;

    /**
     * 预订证件类型：0身份证 1:护照 2:台胞证 3:港澳通行证
     */
    @ApiModelProperty(value = "预订证件类型")
    @ExcelProperty("预订证件类型")
    private int contactCertNoType;

    @ApiModelProperty(value = "预订人证件号")
    @ExcelProperty("预订人证件号")
    private String contactCertNo;

    @ApiModelProperty(value = "预订备注")
    @ExcelProperty("预订备注")
    private String remark;

    @ApiModelProperty(value = "是否需支付 0需支付  1不需支付")
    @ExcelProperty("是否需支付")
    private int payStatus;

    /**
     * 订单状态 0：无效订单  1: 下单成功 2：下单失败
     */
    @ApiModelProperty(value = "订单状态")
    @ExcelIgnore
    private int status;
    @ExcelProperty("订单状态")
    private String statusDes;

    @ExcelProperty("下单时间")
    private String createTimeStr;

    @Override
    public void setCreateTime(LocalDateTime createTime){
        this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        super.setCreateTime(createTime);
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefOrderNo() {
        return refOrderNo;
    }

    public void setRefOrderNo(String refOrderNo) {
        this.refOrderNo = refOrderNo;
    }

    public String getProductCode() {
        return productCode;
    }

    public void setProductCode(String productCode) {
        this.productCode = productCode;
    }

    public String getUseDate() {
        return useDate;
    }

    public void setUseDate(String useDate) {
        this.useDate = useDate;
    }

    public String getDayPartName() {
        return dayPartName;
    }

    public void setDayPartName(String dayPartName) {
        this.dayPartName = dayPartName;
    }

    public String getDayPartStartTime() {
        return dayPartStartTime;
    }

    public void setDayPartStartTime(String dayPartStartTime) {
        this.dayPartStartTime = dayPartStartTime;
    }

    public String getDayPartEndTime() {
        return dayPartEndTime;
    }

    public void setDayPartEndTime(String dayPartEndTime) {
        this.dayPartEndTime = dayPartEndTime;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public double getSettlePrice() {
        return settlePrice;
    }

    public void setSettlePrice(double settlePrice) {
        this.settlePrice = settlePrice;
    }

    public double getSuggestPrice() {
        return suggestPrice;
    }

    public void setSuggestPrice(double suggestPrice) {
        this.suggestPrice = suggestPrice;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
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

    public int getContactCertNoType() {
        return contactCertNoType;
    }

    public void setContactCertNoType(int contactCertNoType) {
        this.contactCertNoType = contactCertNoType;
    }

    public String getContactCertNo() {
        return contactCertNo;
    }

    public void setContactCertNo(String contactCertNo) {
        this.contactCertNo = contactCertNo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public int getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(int payStatus) {
        this.payStatus = payStatus;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
        if(status == 1){
            this.statusDes = "成功";
        }else if(status == 2){
            this.statusDes = "失败";
        }
    }

    public String getStatusDes() {
        return statusDes;
    }

    public void setStatusDes(String statusDes) {
        this.statusDes = statusDes;
    }
}
