package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

 /**
  * 物品修改领取点库存请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品修改领取点库存请求")
public class ItemChangeStockAddressInventoryRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("ID")
    @Schema(description = "物品ID")
    private Long ID;

    /**
     * 完整库存地址列表
     */
    @JsonProperty("StockAddressList")
    @Schema(description = "完整库存地址列表")
    private List<StockAddressModel> StockAddressList;
}