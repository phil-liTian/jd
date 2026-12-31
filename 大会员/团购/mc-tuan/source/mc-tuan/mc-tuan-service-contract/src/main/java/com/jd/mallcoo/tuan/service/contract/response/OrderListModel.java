package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.OrderListEntity;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 订单列表查询返回参数
 */
@Data
public class OrderListModel {

    /**
     * 订单列表
     */
    @JsonProperty("Orders")
    @Schema(description = "订单列表")
    private List<OrderListEntity> orders;
}
