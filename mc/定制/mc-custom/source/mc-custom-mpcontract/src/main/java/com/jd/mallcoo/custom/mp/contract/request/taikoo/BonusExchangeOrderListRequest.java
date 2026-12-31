package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.tgl.TglBonusExchangeStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025年4月28日13:43:23
 * @Desc 分页查询积分通兑订单列表
 */
public class BonusExchangeOrderListRequest extends BasePageRequest {
    /**
     * 发起项目
     */
    private Long projectId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 兑换时间-开始
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeStartTime;

    /**
     * 兑换时间-结束
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeEndTime;

    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 集团或项目ID
     */
    private Long userId;

    /**
     * 兑换状态
     */
    private Integer exchangeStatus;


    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getExchangeStartTime() {
        return exchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        this.exchangeStartTime = exchangeStartTime;
    }

    public LocalDateTime getExchangeEndTime() {
        return exchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        this.exchangeEndTime = exchangeEndTime;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(Integer exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }
}
