package com.jd.mallcoo.invitelease.service.contract.model.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 租借物品领取地点
 */
@Data
public class StockAddressModel {
    /**
     * 地址ID
     */
    @JsonProperty("AddressId")
    private String AddressId;

    /**
     * 地址
     */
    @JsonProperty("Address")
    private String Address;

    /**
     * 数量
     */
    @JsonProperty("Count")
    private Integer Count;

    /**
     * 是否默认
     */
    @JsonProperty("IsDefault")
    private Integer IsDefault;
}
