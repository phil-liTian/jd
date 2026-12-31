package com.jd.mallcoo.sms.center.service.contract.response.notice;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-02-22
 */
public class SmsBalanceDto {
    /**
     * 主键Id
     */
    @ExcelIgnore
    private String id;
    /**
     * 商场Id
     */
    @ExcelProperty(value = "商场ID")
    private String mallId;
    /**
     * 商场名称
     */
    @ExcelProperty(value = "商场")
    private String mallName;
    /**
     * 发送类型
     */
    @ExcelProperty(value = "发送类型")
    private String smsSendTypeName;
    /**
     * 所属
     */
    @ExcelProperty(value = "所属")
    private String ownerName;
    /**
     * 供应商
     */
    @ExcelProperty(value = "供应商")
    private String supplier;

    /**
     * 账号
     */
    @ExcelProperty(value = "账号")
    private String userId;

    /**
     * 密码
     */
    @ExcelIgnore
    private String password;
    /**
     * 短信类型
     */
    @ExcelProperty(value = "短信类型")
    private String smsTypeName;
    /**
     * 余额
     */
    @ExcelIgnore
    private String balance ;

    /**
     * 剩余条数
     */
    @ExcelIgnore
    private String number ;
    /**
     * 剩余结果（带单位）
     */
    @ExcelProperty(value = "短信余额")
    private String balanceStr;
    //region 销控
    /**
     * 通知人
     */
    @ExcelIgnore
    private String noticeUserName;

    /**
     * 通知人邮箱
     */
    @ExcelIgnore
    private String noticeUserMail;

    public String getNoticeUserName() {
        return noticeUserName;
    }

    public void setNoticeUserName(String noticeUserName) {
        this.noticeUserName = noticeUserName;
    }

    public String getNoticeUserMail() {
        return noticeUserMail;
    }

    public void setNoticeUserMail(String noticeUserMail) {
        this.noticeUserMail = noticeUserMail;
    }

    //endregion
    public String getBalanceStr() {
        return balanceStr;
    }

    public void setBalanceStr(String balanceStr) {
        this.balanceStr = balanceStr;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getMallId() {
        return mallId;
    }

    public void setMallId(String mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getSmsSendTypeName() {
        return smsSendTypeName;
    }

    public void setSmsSendTypeName(String smsSendTypeName) {
        this.smsSendTypeName = smsSendTypeName;
    }

    public String getOwnerName() {
        return ownerName;
    }

    public void setOwnerName(String ownerName) {
        this.ownerName = ownerName;
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getSmsTypeName() {
        return smsTypeName;
    }

    public void setSmsTypeName(String smsTypeName) {
        this.smsTypeName = smsTypeName;
    }

    public String getBalance() {
        return balance;
    }

    public void setBalance(String balance) {
        this.balance = balance;
    }

    public String getNumber() {
        return number;
    }

    public void setNumber(String number) {
        this.number = number;
    }
}
