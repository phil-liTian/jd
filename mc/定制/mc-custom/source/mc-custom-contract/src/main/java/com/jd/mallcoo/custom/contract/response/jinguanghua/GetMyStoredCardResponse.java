package com.jd.mallcoo.custom.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetMyStoredCardResponse {

    @ApiModelProperty(value = "储值卡号")
    private String storecardno;

    @ApiModelProperty(value = "猫酷方唯一订单编号(订单号_张数)")
    private String cardorderno;

    @ApiModelProperty(value = "用户购卡时间")
    private String tradetime;

    @ApiModelProperty(value = "卡面值")
    private String cardamount;

    @ApiModelProperty(value = "用户购卡实际消费金额")
    private String saleamount;

    @ApiModelProperty(value = "卡有效期-开始时间")
    private String starttime;

    @ApiModelProperty(value = "卡有效期-结束时间")
    private String endtime;

    @ApiModelProperty(value = "储值卡状态： 1-未启用,2-正常,3-挂失,4-停用,5-过期,6-回收,7-退卡,8-销毁  (储值卡状态：0-全部，1-可用，2-不可用)")
    private String storecardstatus;

    @ApiModelProperty(value = "可用余额")
    private String availableamount;

    /**
     * 退款状态
     * 2 退款中
     * 1 退款成功
     * 3 退款失败
     * 0 未退款
     */
    @ApiModelProperty(value = "卡退款状态")
    private int refundStatus = 0;
    private String refundStatusStr;

    public String getStorecardno() {
        return storecardno;
    }

    public void setStorecardno(String storecardno) {
        this.storecardno = storecardno;
    }

    public String getCardorderno() {
        return cardorderno;
    }

    public void setCardorderno(String cardorderno) {
        this.cardorderno = cardorderno;
    }

    public String getTradetime() {
        return tradetime;
    }

    public void setTradetime(String tradetime) {
        this.tradetime = tradetime;
    }

    public String getCardamount() {
        return cardamount;
    }

    public void setCardamount(String cardamount) {
        this.cardamount = cardamount;
    }

    public String getSaleamount() {
        return saleamount;
    }

    public void setSaleamount(String saleamount) {
        this.saleamount = saleamount;
    }

    public String getStarttime() {
        return starttime;
    }

    public void setStarttime(String starttime) {
        this.starttime = starttime;
    }

    public String getEndtime() {
        return endtime;
    }

    public void setEndtime(String endtime) {
        this.endtime = endtime;
    }

    public String getStorecardstatus() {
        return storecardstatus;
    }

    public void setStorecardstatus(String storecardstatus) {
        this.storecardstatus = storecardstatus;
    }

    public String getAvailableamount() {
        return availableamount;
    }

    public void setAvailableamount(String availableamount) {
        this.availableamount = availableamount;
    }

    public int getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(int refundStatus) {
        this.refundStatus = refundStatus;
    }

    public String getRefundStatusStr() {
        if(refundStatus == 1)
            return  "退款成功";
        else if(refundStatus == 2)
            return  "退款中";
        else if(refundStatus == 3)
            return  "退款失败";
        return "未退款";
    }

    public void setRefundStatusStr(String refundStatusStr) {
        this.refundStatusStr = refundStatusStr;
    }
}
