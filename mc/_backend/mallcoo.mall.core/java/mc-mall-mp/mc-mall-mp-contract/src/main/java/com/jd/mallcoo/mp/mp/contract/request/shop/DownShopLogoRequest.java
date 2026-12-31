package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 下载商户Logo请求DTO
 * 对应 .NET ShopController.DownShopLogo
 *
 * @author mallcoo
 */
@Data
@Schema(description = "下载商户Logo请求")
public class DownShopLogoRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "商户类型")
    private Integer shopType;

    @Schema(description = "业态类型")
    private Integer commercialTypeID;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "楼层ID")
    private Integer floorID;

    @Schema(description = "铺位号")
    private String doorNo;

    @Schema(description = "信息ID")
    private Integer infoID;

    @Schema(description = "区块ID")
    private Integer blockID;

    @Schema(description = "商户编码")
    private String shopCode;

    @Schema(description = "关键字")
    private String keyword;
}
