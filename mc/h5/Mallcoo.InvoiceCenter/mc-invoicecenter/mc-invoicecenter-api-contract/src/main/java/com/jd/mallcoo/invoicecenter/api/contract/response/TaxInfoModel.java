package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 17:14
 * @desc : 文件描述
 */
public class TaxInfoModel {
    /**
     * 发票抬头
     */
    @JsonProperty("InvoiceTitle")
    private String InvoiceTitle;

    /**
     * 纳税人识别号
     */
    @JsonProperty("TaxPayerNo")
    private String TaxPayerNo;

    /**
     * 地址
     */
    @JsonProperty("Address")
    private String Address;

    /**
     * 电话
     */
    @JsonProperty("Phone")
    private String Phone;

    /**
     * 开户行
     */
    @JsonProperty("DepositBank")
    private String DepositBank;

    /**
     * 银行账户(账号)
     */
    @JsonProperty("BankAccount")
    private String BankAccount;

    /**
     * 备注
     */
    @JsonProperty("Remark")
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
