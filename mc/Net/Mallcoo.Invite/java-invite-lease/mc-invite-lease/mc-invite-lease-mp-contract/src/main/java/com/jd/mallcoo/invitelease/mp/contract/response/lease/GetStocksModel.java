package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

 /**
  * 物品列表数据模型
  */
@Data
@Schema(description = "物品列表数据模型")
public class GetStocksModel {

    /**
     * 库存地址列表
     */
    @JsonProperty("Stocks")
    @Schema(description = "库存地址列表")
    private List<StockAddressModel> Stocks;
}