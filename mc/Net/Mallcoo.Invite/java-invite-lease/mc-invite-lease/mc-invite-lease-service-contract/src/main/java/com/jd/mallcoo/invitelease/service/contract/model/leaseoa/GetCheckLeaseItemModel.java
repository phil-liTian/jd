package com.jd.mallcoo.invitelease.service.contract.model.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 验证出借模型
 */
@Data
public class GetCheckLeaseItemModel {

    /**
     * 库存列表
     */
    @JsonProperty("stock")
    private List<StockAddressModel> stock;

    /**
     * 是否即将归还
     */
    @JsonProperty("isSoonRemand")
    private boolean isSoonRemand;
}
