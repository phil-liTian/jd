package com.jd.mallcoo.invitelease.mp.contract.response.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * 获取租借地点返回模型
  */
@Data
@Schema(description = "获取租借地点返回模型")
public class GetStockAddressesModel {

    /**
     * 库存地址
     */
    @JsonProperty("StockAddress")
    @Schema(description = "库存地址")
    private LeaseConfigModel StockAddress;

    /**
     * 是否同地址
     */
    @JsonProperty("IsSameAddress")
    @Schema(description = "是否同地址")
    private boolean isSameAddress;
}
