package com.jd.mallcoo.mp.mp.contract.request.catering;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商家餐饮配置列表请求
 * 对应 .NET: ShopCateringConfigListRequest
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家餐饮配置列表请求")
public class ShopCateringConfigListRequest {

    @JsonProperty("ShopId")
    @Schema(description = "商家ID")
    private Long shopId;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;

    @JsonProperty("BusinessType")
    @Schema(description = "业务类型")
    private Integer businessType;

    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    @JsonProperty("CategoryID")
    @Schema(description = "业态ID")
    private Long categoryID;

    @JsonProperty("IsBindThirdParty")
    @Schema(description = "是否绑定第三方")
    private Boolean isBindThirdParty;

    @JsonProperty("IsQueueUp")
    @Schema(description = "是否开启排号")
    private Boolean isQueueUp;

    @JsonProperty("QueueUpQualification")
    @Schema(description = "普通排号限制")
    private Integer queueUpQualification;

    @JsonProperty("HasQueueUpBonusSetting")
    @Schema(description = "是否有普通排号积分设置")
    private Boolean hasQueueUpBonusSetting;

    @JsonProperty("IsVipQueueUp")
    @Schema(description = "是否开启VIP排号")
    private Boolean isVipQueueUp;

    @JsonProperty("VipQueueUpQualification")
    @Schema(description = "VIP排号限制")
    private Integer vipQueueUpQualification;

    @JsonProperty("HasVipQueueUpBonusSetting")
    @Schema(description = "是否有VIP排号积分设置")
    private Boolean hasVipQueueUpBonusSetting;

    @JsonProperty("IsBook")
    @Schema(description = "是否开启订座")
    private Boolean isBook;

    @JsonProperty("BookQualification")
    @Schema(description = "订座限制")
    private Integer bookQualification;

    @JsonProperty("HasBookBonusSetting")
    @Schema(description = "是否有订座积分设置")
    private Boolean hasBookBonusSetting;

    @JsonProperty("IsOrderDishes")
    @Schema(description = "是否开启点菜")
    private Boolean isOrderDishes;
}
