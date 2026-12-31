package com.jd.mallcoo.mp.mp.contract.request.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商家点菜配置列表请求DTO
 * 对应 RestaurantController.ShopOrderDishesConfigListView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家点菜配置列表请求")
public class ShopOrderDishesConfigListRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "商户名称", example = "麦当劳")
    private String shopName;

    @Schema(description = "业态ID", example = "1")
    private Long categoryID;

    @Schema(description = "是否绑定第三方", example = "true")
    private Boolean isBindThirdParty;

    @Schema(description = "是否排号", example = "true")
    private Boolean isqueueUp;

    @Schema(description = "排号资格", example = "0")
    private Integer queueUpqulification = 0;

    @Schema(description = "是否有排号积分设置", example = "true")
    private Boolean hasQueueUpBonusSetting;

    @Schema(description = "是否VIP排号", example = "true")
    private Boolean isVipQueueUp;

    @Schema(description = "VIP排号资格", example = "0")
    private Integer vipQueueUpqulification = 0;

    @Schema(description = "是否有VIP排号积分设置", example = "true")
    private Boolean hasVipQueueUpBonusSetting;

    @Schema(description = "是否订座", example = "true")
    private Boolean isbook;

    @Schema(description = "订座资格", example = "0")
    private Integer bookqulification = 0;

    @Schema(description = "是否有订座积分设置", example = "true")
    private Boolean hasBookBonusSetting;

    @Schema(description = "JS回调函数", example = "refreshList")
    private String jsFunc = "";

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;

    @Schema(description = "是否点菜", example = "true")
    private Boolean isOrderDishes;
}
