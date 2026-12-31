package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class ShopSimple2VO {
    /**
     * 商户Id
     */
    @JsonProperty("ID")
    private Long id;
    /**
     * 项目Id
     */
    @JsonProperty("MallID")
    private Long projectId;
    /**
     * 商户名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 业态ID 一级
     */
    @JsonProperty("CommercialTypeID")
    private Integer commercialTypeId;

    /**
     * 业态名称 一级
     */
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;
    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private String shopCode;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
