package com.jd.mallcoo.mp.host.mp.contract.response.selbusiness;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取商户数据响应
 * 对应 .NET SelBusinessController.GetShopItem 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取商户数据响应")
public class ShopItemResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "商户列表")
    private List<ShopItemDto> shopList;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;

    /**
     * 商户数据DTO
     */
    @Data
    @Schema(description = "商户数据")
    public static class ShopItemDto {

        @Schema(description = "商户ID")
        private Long shopId;

        @Schema(description = "商户名称")
        private String shopName;

        @Schema(description = "商户编码")
        private String shopCode;

        @Schema(description = "商户状态")
        private Integer status;
    }
}
