package com.jd.mallcoo.invoicecenter.service.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:41
 * @desc : 文件描述
 */
public class InvoiceTitleDynamicGetRequest {
    private String bizContent;
    private String appId;
    private Long mallID;
    private Integer platForm;

    public String getBizContent() {
        return bizContent;
    }

    public void setBizContent(String bizContent) {
        this.bizContent = bizContent;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Integer getPlatForm() {
        return platForm;
    }

    public void setPlatForm(Integer platForm) {
        this.platForm = platForm;
    }
}
