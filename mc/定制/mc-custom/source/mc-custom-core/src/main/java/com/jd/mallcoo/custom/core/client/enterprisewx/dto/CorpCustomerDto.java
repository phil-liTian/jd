package com.jd.mallcoo.custom.core.client.enterprisewx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:39
 * @desc : 文件描述
 */
public class CorpCustomerDto {

    private Integer id;

    /**
     * 企微UserID
     */
    private String externalUserId = "";
    /**
     * 猫酷用户ID
     */
    private int mcUserId = 0;

    /**
     * 客户手机号（猫酷用户手机号）
     */
    private String mobile = "";
    /**
     * 企微客户名称
     */
    private String name = "";
    /**
     * openId
     */
    private String openId = "";


    public String getExternalUserId() {
        return externalUserId;
    }

    public void setExternalUserId(String externalUserId) {
        this.externalUserId = externalUserId;
    }

    public int getMcUserId() {
        return mcUserId;
    }

    public void setMcUserId(int mcUserId) {
        this.mcUserId = mcUserId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }


    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }
}
