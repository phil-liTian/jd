package com.jd.mallcoo.mp.mp.contract.dto.catering;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商家餐饮配置列表项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家餐饮配置列表项")
public class ShopCateringConfigListItemDto {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    @JsonProperty("CategoryID")
    @Schema(description = "业态ID")
    private Long categoryID;

    @JsonProperty("CategoryName")
    @Schema(description = "业态名称")
    private String categoryName;

    @JsonProperty("ThirdPartyShopID")
    @Schema(description = "第三方商户ID")
    private String thirdPartyShopID;

    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称")
    private String thirdPartyName;

    @JsonProperty("IsBindThirdParty")
    @Schema(description = "是否绑定第三方")
    private Boolean isBindThirdParty;

    @JsonProperty("IsQueueUp")
    @Schema(description = "是否开启排号")
    private Boolean isQueueUp;

    @JsonProperty("QueueUpQualification")
    @Schema(description = "普通排号限制")
    private String queueUpQualification;

    @JsonProperty("HasQueueUpBonusSetting")
    @Schema(description = "是否有普通排号积分设置")
    private Boolean hasQueueUpBonusSetting;

    @JsonProperty("IsVIPQueueUp")
    @Schema(description = "是否开启VIP排号")
    private Boolean isVIPQueueUp;

    @JsonProperty("VipQueueUpQualification")
    @Schema(description = "VIP排号限制")
    private String vipQueueUpQualification;

    @JsonProperty("HasVipQueueUpBonusSetting")
    @Schema(description = "是否有VIP排号积分设置")
    private Boolean hasVipQueueUpBonusSetting;

    @JsonProperty("IsBook")
    @Schema(description = "是否开启订座")
    private Boolean isBook;

    @JsonProperty("BookQualification")
    @Schema(description = "订座限制")
    private String bookQualification;

    @JsonProperty("HasBookBonusSetting")
    @Schema(description = "是否有订座积分设置")
    private Boolean hasBookBonusSetting;

    @JsonProperty("IsOrderDishes")
    @Schema(description = "是否开启点菜")
    private Boolean isOrderDishes;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
