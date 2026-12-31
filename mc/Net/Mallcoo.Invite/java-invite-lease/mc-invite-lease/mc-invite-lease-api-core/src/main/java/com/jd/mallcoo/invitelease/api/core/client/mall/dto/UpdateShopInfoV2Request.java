package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import com.jd.mallcoo.mallservice.contract.service.UpdateShopInfoRequest;

public class UpdateShopInfoV2Request extends UpdateShopInfoRequest {
    /**
     * 营业状态
     */
    private Integer opStatus;

    public Integer getOpStatus() {
        return opStatus;
    }

    public void setOpStatus(Integer opStatus) {
        this.opStatus = opStatus;
    }
}