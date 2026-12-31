package com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:35
 * @desc : 文件描述
 */
public class CorpUserDto {
    /**
     * 负责客户数
     */
    private int customerCount = 0;
    /**
     * 负责客户群数
     */
    private int customerGroupCount = 0;
    /**
     * 用户名称
     */
    private String name = "";
    /**
     * 企业微信用户ID
     */
    private String qywxUserId = "";

    public int getCustomerCount() {
        return customerCount;
    }

    public void setCustomerCount(int customerCount) {
        this.customerCount = customerCount;
    }

    public int getCustomerGroupCount() {
        return customerGroupCount;
    }

    public void setCustomerGroupCount(int customerGroupCount) {
        this.customerGroupCount = customerGroupCount;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getQywxUserId() {
        return qywxUserId;
    }

    public void setQywxUserId(String qywxUserId) {
        this.qywxUserId = qywxUserId;
    }
}
