package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopSimpleDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据商场ID获取商户列表响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "根据商场ID获取商户列表响应")
public class ShopListByMallResponse {

    @JsonProperty("Total")
    @Schema(description = "总数")
    private Integer total;

    @JsonProperty("ShopList")
    @Schema(description = "商户列表")
    private List<ShopSimpleDto> shopList;
}