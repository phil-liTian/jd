package com.jd.mallcoo.invitelease.service.contract.request.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * OA租借归还物品请求
 */
@Data
public class OALeaseRemandItemRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    private String OrderNo;

    /**
     * 地址ID
     */
    @JsonProperty("AddressId")
    private String AddressId;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    private Long UpdatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String Updator;
}
