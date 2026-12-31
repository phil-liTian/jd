package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponConfigModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 高级配置响应
 * 对应 .NET: AdvancedConfig ViewBag
 *
 * @author mallcoo
 */
@Data
@Schema(description = "高级配置响应")
public class AdvancedConfigResponse {

    @JsonProperty("MallConfig")
    @Schema(description = "商场配置")
    private MallConfigDTO mallConfig;

    @JsonProperty("Mid")
    @Schema(description = "商场ID")
    private Long mid;

    @JsonProperty("CouponConfig")
    @Schema(description = "卡券配置")
    private CouponConfigModel couponConfig;

    @JsonProperty("MallCardSetting")
    @Schema(description = "会员卡配置")
    private MallCardSettingDTO mallCardSetting;

    @JsonProperty("ProductModuleList")
    @Schema(description = "产品模块列表")
    private List<ProductModuleDTO> productModuleList;

    @JsonProperty("ProductPackageList")
    @Schema(description = "产品包列表")
    private List<ProductPackageDto> productPackageList;
}
