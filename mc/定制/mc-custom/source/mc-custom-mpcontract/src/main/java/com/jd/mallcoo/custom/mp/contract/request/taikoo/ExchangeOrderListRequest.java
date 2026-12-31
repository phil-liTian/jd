package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/6 15:51
 * @Desc 分页查询积分兑券订单列表
 */
public class ExchangeOrderListRequest extends BasePageRequest {
    /**
     * 配置编号
     */
    private String settingNo;

    /**
     * 配置名称
     */
    private String settingName;

    /**
     * 一级分类id
     */
    private List<Long> categorys;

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
     * 退款单号
     */
    private String refundOrderNo;

    /**
     * 会员手机号
     */
    private String mobile;

    /**
     * 所属项目
     */
    private String mallCode;

    /**
     * 兑换状态
     */
    private Integer exchangeStatus;

    /**
     * 订单类型 1：订单 2:退单
     */
    private Integer orderType;

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
    }

    public String getSettingName() {
        return settingName;
    }

    public void setSettingName(String settingName) {
        this.settingName = settingName;
    }


    public List<Long> getCategorys() {
        return categorys;
    }

    public void setCategorys(List<Long> categorys) {
        this.categorys = categorys;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }


    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public Integer getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(Integer exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public Integer getOrderType() {
        return orderType;
    }

    public void setOrderType(Integer orderType) {
        this.orderType = orderType;
    }
}
