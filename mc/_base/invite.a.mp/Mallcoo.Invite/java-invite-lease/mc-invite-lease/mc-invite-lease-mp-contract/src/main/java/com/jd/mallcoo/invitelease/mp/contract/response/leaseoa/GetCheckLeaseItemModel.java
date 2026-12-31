package com.jd.mallcoo.invitelease.mp.contract.response.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

 /**
  * 验证出借模型
  */
@Data
@Schema(description = "验证出借模型")
public class GetCheckLeaseItemModel {

    /**
     * 库存列表
     */
    @JsonProperty("stock")
    @Schema(description = "库存列表")
    private List<StockAddressModel> stock;

    /**
     * 是否即将归还
     */
    @JsonProperty("isSoonRemand")
    @Schema(description = "是否即将归还")
    private boolean isSoonRemand;
}
