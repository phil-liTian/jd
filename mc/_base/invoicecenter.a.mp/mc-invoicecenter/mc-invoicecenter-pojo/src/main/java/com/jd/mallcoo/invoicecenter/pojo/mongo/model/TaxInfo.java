package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:28
 * @desc : 文件描述
 */
public class TaxInfo {
    /**
     * 发票抬头
     */
    @Field("InvoiceTitle")
    private String InvoiceTitle;

    /**
     * 纳税人识别号
     */
    @Field("TaxPayerNo")
    private String TaxPayerNo;

    /**
     * 地址
     */
    @Field("Address")
    private String Address;

    /**
     * 电话
     */
    @Field("Phone")
    private String Phone;

    /**
     * 开户行
     */
    @Field("DepositBank")
    private String DepositBank;

    /**
     * 银行账户(账号)
     */
    @Field("BankAccount")
    private String BankAccount;

    /**
     * 备注
     */
    @Field("Remark")
    private String Remark;

    public String getInvoiceTitle() {
        return InvoiceTitle;
    }

    public void setInvoiceTitle(String invoiceTitle) {
        InvoiceTitle = invoiceTitle;
    }

    public String getTaxPayerNo() {
        return TaxPayerNo;
    }

    public void setTaxPayerNo(String taxPayerNo) {
        TaxPayerNo = taxPayerNo;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        Phone = phone;
    }

    public String getDepositBank() {
        return DepositBank;
    }

    public void setDepositBank(String depositBank) {
        DepositBank = depositBank;
    }

    public String getBankAccount() {
        return BankAccount;
    }

    public void setBankAccount(String bankAccount) {
        BankAccount = bankAccount;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }
}
