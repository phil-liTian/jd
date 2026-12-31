package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-26
 */
public class CircleOrDraftCircleDto extends CommunityCircleDto{
    /**
     * 商户资料
     */
    @JsonProperty(value = "ShopData")
    @ApiModelProperty(name = "ShopData",value = "商户资料")
    private String shopData;
    /**
     * 审核不通过以及驳回的原因
     */
    @JsonProperty(value = "AuditRemarks")
    @ApiModelProperty(name = "AuditRemarks",value = "审核不通过以及驳回的原因")
    private String auditRemarks;

    public String getAuditRemarks() {
        return auditRemarks;
    }

    public void setAuditRemarks(String auditRemarks) {
        this.auditRemarks = auditRemarks;
    }

    public String getShopData() {
        return shopData;
    }

    public void setShopData(String shopData) {
        this.shopData = shopData;
    }
}
