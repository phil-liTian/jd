package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.ShopDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商户编辑页面响应DTO
 * 对应 .NET ShopController.EditV2 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户编辑页面响应")
public class ShopEditResponse {

    @JsonProperty("IsHaveBlock")
    @Schema(description = "是否有区块")
    private Boolean isHaveBlock;

    @JsonProperty("BonusRuleUrl")
    @Schema(description = "积分规则URL")
    private String bonusRuleUrl;

    @JsonProperty("Shop")
    @Schema(description = "商户信息（编辑时）")
    private ShopDTO shop;

    @JsonProperty("Mall")
    @Schema(description = "商场信息")
    private MallDetailDto mall;

    @JsonProperty("ShopConfig")
    @Schema(description = "商户配置信息（编辑时）")
    private ShopConfigDetailDto shopConfig;

    @JsonProperty("IsMallMap")
    @Schema(description = "是否使用猫酷地图")
    private Boolean isMallMap;

    @JsonProperty("MallCategoryList")
    @Schema(description = "业态分类列表")
    private List<MallCategoryDto> mallCategoryList;
}
