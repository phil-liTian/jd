package com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-25
 */
public class ExchangeRecordDto {

    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime createTime;

    @ExcelProperty(index = 6, value = "兑换时间")
    private  String createTimeStr;
    
    @JsonProperty("Id")
    private long id;
    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    @ExcelProperty(index = 1, value = "用户ID")
    private long userId;
    /**
     * 订单编号
     */
    @JsonProperty("OrderNo")
    @ExcelProperty(index = 0, value = "订单编号")
    private String orderNo;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @ExcelProperty(index = 2, value = "会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ExcelProperty(index = 3, value = "手机号")
    private String mobile;
    /**
     * 猫酷积分
     */
    @JsonProperty("Bonus")
    @ExcelProperty(index = 4, value = "积分(消耗)")
    private long bonus;
    /**
     * ThePoint积分
     */
    @JsonProperty("ThePoint")
    @ExcelIgnore
    private long thePoint;

    /**
     * ThePoint积分
     */
    @ExcelProperty(index = 5, value = "The Point积分(获得)")
    private String thePointStr;
    /**
     * 状态
     * 0:执行中
     * 1：兑换失败
     * 2：兑换成功
     */
    @JsonProperty("Status")
    @ExcelIgnore
    private Integer status;

    /**
     * 状态
     * 0:执行中
     * 1：兑换失败
     * 2：兑换成功
     */
    @JsonProperty("StatusName")
    @ExcelProperty(index = 7, value = "订单状态")
    private String statusName;
    /**
     * 说明
     */
    @JsonProperty("Remarks")
    @ExcelProperty(index = 8, value = "说明")
    private String  remarks;

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public String getThePointStr() {
        return thePointStr;
    }

    public String getStatusName() {
        return statusName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        if(this.createTime!=null){
            this.createTimeStr= DateTimeUtil.getLocalDateTimeToStr(this.createTime,"yyyy-MM-dd HH:mm:ss");
        }
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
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

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = -bonus;
    }

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = +thePoint;
        this.thePointStr="+"+thePoint;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
        switch (this.status){
            case 0:
                this.statusName="兑换中";
                break;
            case 1:
                this.statusName="兑换失败";
                break;
            case 2:
                this.statusName="兑换成功";
                break;
            default:
                this.statusName="未知";
                break;
        }
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        if(remarks.equals("success")){
            this.remarks = "";
        }else{
            this.remarks = remarks;
        }
    }
}
