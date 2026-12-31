package com.jd.mallcoo.invitelease.service.contract.request.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * OA获取订单列表请求
 */
@Data
public class OAGetOrderListRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private String Status;

    /**
     * 查询条件
     */
    @JsonProperty("Query")
    private String Query;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer PageIndex;

    /**
     * 每页大小
     */
    @JsonProperty("PageSize")
    private Integer PageSize;
}
