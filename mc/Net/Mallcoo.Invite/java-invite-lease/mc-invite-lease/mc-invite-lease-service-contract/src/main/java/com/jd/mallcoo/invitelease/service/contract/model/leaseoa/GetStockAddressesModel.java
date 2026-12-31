package com.jd.mallcoo.invitelease.service.contract.model.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取租借地点返回模型
 */
@Data
public class GetStockAddressesModel {

    /**
     * 库存地址
     */
    @JsonProperty("StockAddress")
    private LeaseConfigModel StockAddress;

    /**
     * 是否同地址
     */
    @JsonProperty("IsSameAddress")
    private boolean isSameAddress;
}
