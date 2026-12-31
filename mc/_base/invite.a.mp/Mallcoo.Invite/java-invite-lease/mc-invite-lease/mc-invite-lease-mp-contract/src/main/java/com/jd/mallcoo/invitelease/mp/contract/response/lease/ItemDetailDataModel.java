package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

 /**
  * 物品详情数据模型
  */
@Data
@Schema(description = "物品详情数据模型")
public class ItemDetailDataModel {

    /**
     * 物品实体
     */
    @JsonProperty("ItemInfo")
    @Schema(description = "物品实体")
    private LeaseItemInfoModel itemInfo;

    /**
     * 库存地址列表
     */
    @JsonProperty("Stocks")
    @Schema(description = "库存地址列表")
    private List<StockAddressModel> stocks;

    /**
     * 会员卡配置列表
     */
    @JsonProperty("MemberCardConfigModelList")
    @Schema(description = "会员卡配置列表")
    private List<MemberCardConfigModel> memberCardConfigModelList;
}