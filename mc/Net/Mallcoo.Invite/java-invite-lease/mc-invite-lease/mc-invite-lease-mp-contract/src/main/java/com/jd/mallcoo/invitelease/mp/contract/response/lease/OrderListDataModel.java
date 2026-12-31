package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

 /**
  * 订单列表数据模型
  */
@Data
@Schema(description = "订单列表数据模型")
public class OrderListDataModel {

    /**
     * 地址列表
     */
    @JsonProperty("AddressList")
    @Schema(description = "地址列表")
    private List<StockAddressModel> AddressList;
}