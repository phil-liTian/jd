package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 15:16
 * @desc : 文件描述
 */
public class GetInvoiceConfigRequest extends BaseMallIdRequest {
    /**
     * 发票配置ID
     */
    private Long id;

    /**
     * 开票平台
     */
    private Integer platform;

    /**
     * 开票业务
     */
    private Integer businessType;

    /**
     *  业务编号
     */
    private String businessNumber;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getPlatform() {
        return platform;
    }

    public void setPlatform(Integer platform) {
        this.platform = platform;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getBusinessNumber() {
        return businessNumber;
    }

    public void setBusinessNumber(String businessNumber) {
        this.businessNumber = businessNumber;
    }
}
