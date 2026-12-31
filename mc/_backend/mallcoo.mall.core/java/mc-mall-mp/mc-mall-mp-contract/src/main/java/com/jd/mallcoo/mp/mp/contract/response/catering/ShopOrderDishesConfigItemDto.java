package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 点菜配置项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "点菜配置项")
public class ShopOrderDishesConfigItemDto {

    @Schema(description = "配置ID")
    private Long id;

    @Schema(description = "商户ID")
    private Long shopId;

    @Schema(description = "商户名称")
    private String shopName;

    @Schema(description = "业态ID")
    private Long categoryID;

    @Schema(description = "业态名称")
    private String categoryName;

    @Schema(description = "是否绑定第三方")
    private Boolean isBindThirdParty;

    @Schema(description = "是否排号")
    private Boolean isqueueUp;

    @Schema(description = "排号资格")
    private Integer queueUpqulification;

    @Schema(description = "是否有排号积分设置")
    private Boolean hasQueueUpBonusSetting;

    @Schema(description = "是否VIP排号")
    private Boolean isVipQueueUp;

    @Schema(description = "VIP排号资格")
    private Integer vipQueueUpqulification;

    @Schema(description = "是否有VIP排号积分设置")
    private Boolean hasVipQueueUpBonusSetting;

    @Schema(description = "是否订座")
    private Boolean isbook;

    @Schema(description = "订座资格")
    private Integer bookqulification;

    @Schema(description = "是否有订座积分设置")
    private Boolean hasBookBonusSetting;

    @Schema(description = "是否点菜")
    private Boolean isOrderDishes;
}
