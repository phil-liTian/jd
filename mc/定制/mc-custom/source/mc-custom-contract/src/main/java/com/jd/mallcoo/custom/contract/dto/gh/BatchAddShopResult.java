package com.jd.mallcoo.custom.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-14
 */
public class BatchAddShopResult {

    /**
     * 成功
     */
    @JsonProperty("SuccessList")
    private List<ShopInfoDto> successList;
    /**
     * 失败
     */
    @JsonProperty("FailList")
    private List<ShopInfoDto> failList;

    public List<ShopInfoDto> getSuccessList() {
        return successList;
    }

    public void setSuccessList(List<ShopInfoDto> successList) {
        this.successList = successList;
    }

    public List<ShopInfoDto> getFailList() {
        return failList;
    }

    public void setFailList(List<ShopInfoDto> failList) {
        this.failList = failList;
    }
}
