package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseOrderStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.PayType;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@Schema(description = "订单导出模型")
public class OrderExportModel {
    @ExcelProperty("订单号")
    @Schema(description = "订单号")
    private String orderNo;

    @ExcelProperty("租借物品名称")
    @Schema(description = "租借物品名称")
    private String lName;

    @ExcelProperty("手机号")
    @Schema(description = "手机号")
    private String mobile;

    @ExcelProperty("会员卡号")
    @Schema(description = "会员卡号")
    private String cardNo;

    @ExcelProperty("租借数量")
    @Schema(description = "租借数量")
    private Integer num;

    @ExcelProperty("押金金额")
    @Schema(description = "押金金额")
    private Double amount;

    @ExcelIgnore
    @Schema(description = "预约时间")
    private LocalDateTime reservationTime;
    
    @ExcelProperty("预约时间")
    @Schema(description = "预约时间")
    private String reservationTimeStr;

    @ExcelIgnore
    @Schema(description = "押金支付时间")
    private LocalDateTime payTime;
    
    @ExcelProperty("押金支付时间")
    @Schema(description = "押金支付时间")
    private String payTimeStr;

    @ExcelIgnore
    @Schema(description = "押金支付方式")
    private Integer payType;
    
    @ExcelProperty("押金支付方式")
    @Schema(description = "押金支付方式")
    private String payTypeDesc;

    @ExcelIgnore
    @Schema(description = "租借时间")
    private LocalDateTime leaseTime;
    
    @ExcelProperty("租借时间")
    @Schema(description = "租借时间")
    private String leaseTimeStr;

    @ExcelProperty("领取点")
    @Schema(description = "领取点")
    private String receiveAddress;

    @ExcelIgnore
    @Schema(description = "归还时间")
    private LocalDateTime remandTime;
    
    @ExcelProperty("归还时间")
    @Schema(description = "归还时间")
    private String remandTimeStr;

    @ExcelIgnore
    @Schema(description = "退款时间")
    private LocalDateTime refundTime;
    
    @ExcelProperty("退款时间")
    @Schema(description = "退款时间")
    private String refundTimeStr;

    @ExcelProperty("归还点")
    @Schema(description = "归还点")
    private String remandAddress;

    @ExcelProperty("服务费")
    @Schema(description = "服务费")
    private Double ufAmount;

    @ExcelIgnore
    @Schema(description = "服务费支付方式")
    private Integer ufPayType;
    
    @ExcelProperty("服务费支付方式")
    @Schema(description = "服务费支付方式")
    private String ufPayTypeDesc;

    @ExcelIgnore
    @Schema(description = "订单状态")
    private Integer status;
    
    @ExcelProperty("订单状态")
    @Schema(description = "订单状态")
    private String statusDesc;

    // Getters and Setters
    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getlName() {
        return lName;
    }

    public void setlName(String lName) {
        this.lName = lName;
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

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public LocalDateTime getReservationTime() {
        return reservationTime;
    }

    public void setReservationTime(LocalDateTime reservationTime) {
        this.reservationTime = reservationTime;
        if (reservationTime != null) {
            this.reservationTimeStr = reservationTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getReservationTimeStr() {
        return reservationTimeStr;
    }

    public void setReservationTimeStr(String reservationTimeStr) {
        this.reservationTimeStr = reservationTimeStr;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
        if (payTime != null) {
            this.payTimeStr = payTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
        this.payTypeDesc = getPayTypeDesc(payType);
    }

    public String getPayTypeDesc() {
        return payTypeDesc;
    }

    public void setPayTypeDesc(String payTypeDesc) {
        this.payTypeDesc = payTypeDesc;
    }

    public LocalDateTime getLeaseTime() {
        return leaseTime;
    }

    public void setLeaseTime(LocalDateTime leaseTime) {
        this.leaseTime = leaseTime;
        if (leaseTime != null) {
            this.leaseTimeStr = leaseTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getLeaseTimeStr() {
        return leaseTimeStr;
    }

    public void setLeaseTimeStr(String leaseTimeStr) {
        this.leaseTimeStr = leaseTimeStr;
    }

    public String getReceiveAddress() {
        return receiveAddress;
    }

    public void setReceiveAddress(String receiveAddress) {
        this.receiveAddress = receiveAddress;
    }

    public LocalDateTime getRemandTime() {
        return remandTime;
    }

    public void setRemandTime(LocalDateTime remandTime) {
        this.remandTime = remandTime;
        if (remandTime != null) {
            this.remandTimeStr = remandTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getRemandTimeStr() {
        return remandTimeStr;
    }

    public void setRemandTimeStr(String remandTimeStr) {
        this.remandTimeStr = remandTimeStr;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
        if (refundTime != null) {
            this.refundTimeStr = refundTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getRefundTimeStr() {
        return refundTimeStr;
    }

    public void setRefundTimeStr(String refundTimeStr) {
        this.refundTimeStr = refundTimeStr;
    }

    public String getRemandAddress() {
        return remandAddress;
    }

    public void setRemandAddress(String remandAddress) {
        this.remandAddress = remandAddress;
    }

    public Double getUfAmount() {
        return ufAmount;
    }

    public void setUfAmount(Double ufAmount) {
        this.ufAmount = ufAmount;
    }

    public Integer getUfPayType() {
        return ufPayType;
    }

    public void setUfPayType(Integer ufPayType) {
        this.ufPayType = ufPayType;
        this.ufPayTypeDesc = getPayTypeDesc(ufPayType);
    }

    public String getUfPayTypeDesc() {
        return ufPayTypeDesc;
    }

    public void setUfPayTypeDesc(String ufPayTypeDesc) {
        this.ufPayTypeDesc = ufPayTypeDesc;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
        if (status != null) {
            for (LeaseOrderStatus leaseOrderStatus : LeaseOrderStatus.values()) {
                if (leaseOrderStatus.getValue() == status) {
                    this.statusDesc = getStatusDesc(leaseOrderStatus);
                    break;
                }
            }
        }
    }

    public String getStatusDesc() {
        return statusDesc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    /**
     * 根据支付方式类型获取描述
     */
    private String getPayTypeDesc(Integer payType) {
        if (payType == null) {
            return "";
        }
        return PayType.getDescriptionByCode(payType);
    }

    /**
     * 根据订单状态获取描述
     */
    private String getStatusDesc(LeaseOrderStatus status) {
        if (status == null) {
            return "";
        }
        switch (status) {
            case None:
                return "无意义";
            case Success:
                return "订单完成";
            case Close:
                return "订单关闭";
            case RefundFailed:
                return "退款失败";
            case Refunding:
                return "退款中";
            case WaitPay:
                return "待支付";
            case Reservation:
                return "已预约";
            case WaitLend:
                return "待出借";
            case WaitRemand:
                return "待归还";
            case TimeOutWaitRemand:
                return "待归还（已超时）";
            case Loss:
                return "遗失";
            case WaitUFPay:
                return "已归还，待支付使用费";
            default:
                return "";
        }
    }
}
