package com.jd.mallcoo.custom.mp.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.tgl.TglBonusExchangeStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdDto;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025-4-28 13:43:33
 * @Desc 积分通兑订单
 */
public class BonusExchangeOrderDto extends BaseIdDto {

    /**
     * 订单编号
     */
    private String orderNo;


    /**
     * 兑换业务单号
     */
    private String businessId;

    /**
     * 退单业务单号
     */
    private String refundBusinessId;

    /**
     * 发起项目ID
     */
    private long projectId;

    /**
     * 发起项目Code
     */
    private String projectCode;

    /**
     * 发起项目名称
     */
    private String projectName;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 集团用户ID
     */
    private long groupUserId;

    /**
     * 项目用户ID
     */
    private long projectUserId;

    /**
     * 项目会员卡号
     */
    private String projectCardNo;

    /**
     * 集团会员卡号
     */
    private String groupCardNo;

    /**
     * 支付积分
     */
    private double paidBonus;

    /**
     * 获得积分
     */
    private double earnedBonus;

    /**
     * 订单状态
     */
    private TglBonusExchangeStatusEnum orderStatus;

    /**
     * 订单状态
     */
    private String orderStatusStr;

    /**
     * 备注
     */
    private String remark;

    /**
     * 兑换时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeTime;

    /**
     * 退单时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundTime;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getRefundBusinessId() {
        return refundBusinessId;
    }

    public void setRefundBusinessId(String refundBusinessId) {
        this.refundBusinessId = refundBusinessId;
    }

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public String getProjectCode() {
        return projectCode;
    }

    public void setProjectCode(String projectCode) {
        this.projectCode = projectCode;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getGroupUserId() {
        return groupUserId;
    }

    public void setGroupUserId(long groupUserId) {
        this.groupUserId = groupUserId;
    }

    public long getProjectUserId() {
        return projectUserId;
    }

    public void setProjectUserId(long projectUserId) {
        this.projectUserId = projectUserId;
    }

    public String getProjectCardNo() {
        return projectCardNo;
    }

    public void setProjectCardNo(String projectCardNo) {
        this.projectCardNo = projectCardNo;
    }

    public String getGroupCardNo() {
        return groupCardNo;
    }

    public void setGroupCardNo(String groupCardNo) {
        this.groupCardNo = groupCardNo;
    }

    public double getPaidBonus() {
        return paidBonus;
    }

    public void setPaidBonus(double paidBonus) {
        this.paidBonus = paidBonus;
    }

    public double getEarnedBonus() {
        return earnedBonus;
    }

    public void setEarnedBonus(double earnedBonus) {
        this.earnedBonus = earnedBonus;
    }

    public TglBonusExchangeStatusEnum getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(TglBonusExchangeStatusEnum orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getOrderStatusStr() {
        if(orderStatus != null){
             return orderStatus.getDesc();
         }
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }
}
