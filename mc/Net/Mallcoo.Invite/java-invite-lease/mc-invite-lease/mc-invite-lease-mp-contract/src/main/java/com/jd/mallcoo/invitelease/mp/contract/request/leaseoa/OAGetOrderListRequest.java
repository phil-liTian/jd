package com.jd.mallcoo.invitelease.mp.contract.request.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * OA获取订单列表请求
  */
@Data
@Schema(description = "OA获取订单列表请求")
public class OAGetOrderListRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long MallID;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private String Status;

    /**
     * 查询条件
     */
    @JsonProperty("Query")
    @Schema(description = "查询条件")
    private String Query;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer PageIndex;

    /**
     * 每页大小
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer PageSize;
}
