package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商家订座配置列表响应DTO
 * 对应 RestaurantController.ShopBookConfigListView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家订座配置列表响应")
public class ShopBookConfigListResponse<ShopBookConfigItemDto> extends ShopCateringConfigListResponse<ShopBookConfigItemDto> {

}
