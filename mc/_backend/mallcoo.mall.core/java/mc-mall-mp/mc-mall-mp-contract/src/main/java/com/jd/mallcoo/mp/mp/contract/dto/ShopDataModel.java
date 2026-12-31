package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 查询返回对象数据
 */
@Data
@Schema(description = "查询返回对象数据")
public class ShopDataModel {

    /**
     * 商家列表
     */
    @JsonProperty("data")
    @Schema(description = "商家列表")
    private List<ShopSelModel> data;

    /**
     * 业态列表
     */
    @JsonProperty("data2")
    @Schema(description = "业态列表")
    private List<ShopCommercial> data2;
}
