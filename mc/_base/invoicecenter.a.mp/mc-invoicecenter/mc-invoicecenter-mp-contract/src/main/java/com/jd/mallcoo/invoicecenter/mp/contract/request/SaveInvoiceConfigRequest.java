package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/8/18 17:38
 * @desc : 文件描述
 */
public class SaveInvoiceConfigRequest extends BaseIdRequest<Long> {
    /**
     * 纳税人简称(企业简称)
     */
    private String SalesTaxShorter;

    /**
     * 电话
     */
    private String SalesTaxPhone;

    /**
     * 最大开票金额（元）
     */
    private double MaxInvoiceAmount;

    /**
     * 是否开启开票时间限制
     */
    private boolean IsTimeLimited = false;

    /**
     * 类型 1：仅开具交易时间{}天内的订单发票  2：仅开具上月{}号之后的订单发票
     */
    private Integer TimeLimitedType;

    /**
     * 具体值
     */
    private Integer TimeLimitedValue = 1;

    /**
     * 仅开具上月{}号之后的订单发票
     */
    private Integer stimeLimitedValue = 1;

    /**
     * 开启备注
     */
    private boolean openRemark;

    /**
     * 备注
     */
    private String remark;

    /**
     * 邮箱
     */
    private boolean Email = true;

    /**
     * 短信
     */
    private boolean sms;

    /**
     * 微信
     */
    private boolean weChat;

    /**
     * 支付宝
     */
    private boolean alipay;

    public String getSalesTaxShorter() {
        return SalesTaxShorter;
    }

    public void setSalesTaxShorter(String salesTaxShorter) {
        SalesTaxShorter = salesTaxShorter;
    }

    public String getSalesTaxPhone() {
        return SalesTaxPhone;
    }

    public void setSalesTaxPhone(String salesTaxPhone) {
        SalesTaxPhone = salesTaxPhone;
    }

    public double getMaxInvoiceAmount() {
        return MaxInvoiceAmount;
    }

    public void setMaxInvoiceAmount(double maxInvoiceAmount) {
        MaxInvoiceAmount = maxInvoiceAmount;
    }

    public boolean isTimeLimited() {
        return IsTimeLimited;
    }

    public void setTimeLimited(boolean timeLimited) {
        IsTimeLimited = timeLimited;
    }

    public Integer getTimeLimitedType() {
        return TimeLimitedType;
    }

    public void setTimeLimitedType(Integer timeLimitedType) {
        TimeLimitedType = timeLimitedType;
    }

    public Integer getTimeLimitedValue() {
        return TimeLimitedValue;
    }

    public void setTimeLimitedValue(Integer timeLimitedValue) {
        TimeLimitedValue = timeLimitedValue;
    }

    public boolean isOpenRemark() {
        return openRemark;
    }

    public void setOpenRemark(boolean openRemark) {
        this.openRemark = openRemark;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public boolean isEmail() {
        return Email;
    }

    public void setEmail(boolean email) {
        Email = email;
    }

    public boolean isSms() {
        return sms;
    }

    public void setSms(boolean sms) {
        this.sms = sms;
    }

    public boolean isWeChat() {
        return weChat;
    }

    public void setWeChat(boolean weChat) {
        this.weChat = weChat;
    }

    public boolean isAlipay() {
        return alipay;
    }

    public void setAlipay(boolean alipay) {
        this.alipay = alipay;
    }

    public Integer getStimeLimitedValue() {
        return stimeLimitedValue;
    }

    public void setStimeLimitedValue(Integer stimeLimitedValue) {
        this.stimeLimitedValue = stimeLimitedValue;
    }
}
