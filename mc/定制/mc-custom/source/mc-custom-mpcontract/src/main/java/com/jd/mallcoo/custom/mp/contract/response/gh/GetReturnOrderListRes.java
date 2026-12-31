package com.jd.mallcoo.custom.mp.contract.response.gh;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class GetReturnOrderListRes extends BaseDto {

    /**
     * 业务 退款编号
     */
    @ApiModelProperty(value = "退款编号")
    @ExcelProperty("退款编号")
    private String refundOrderNo;

    @ApiModelProperty(value = "订单编号")
    @ExcelProperty("订单编号")
    private String orderNo;

    @ApiModelProperty(value = "票务系统 - 订单编号")
    @ExcelProperty("票务系统编号")
    private String refOrderNo;


    @ApiModelProperty(value = "退单数量")
    @ExcelProperty("退单数量")
    private int quantity;


    @ApiModelProperty(value = "退单原因")
    @ExcelProperty("退单原因")
    private String reason;


    @ApiModelProperty(value = "退单电子票号")
    @ExcelProperty("退单电子票号")
    private String eTicketNo;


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
     * 订单状态 0：失败  1: 成功
     */
    @ApiModelProperty(value = "状态")
    @ExcelIgnore
    private int status;
    @ExcelProperty("订单状态")
    private String statusDes;

    @ExcelProperty("退单单时间")
    private String createTimeStr;

    @Override
    public void setCreateTime(LocalDateTime createTime){
        this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        super.setCreateTime(createTime);
    }


    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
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

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String geteTicketNo() {
        return eTicketNo;
    }

    public void seteTicketNo(String eTicketNo) {
        this.eTicketNo = eTicketNo;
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

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getStatusDes() {
        return statusDes;
    }

    public void setStatusDes(String statusDes) {
        this.statusDes = statusDes;
    }
}
