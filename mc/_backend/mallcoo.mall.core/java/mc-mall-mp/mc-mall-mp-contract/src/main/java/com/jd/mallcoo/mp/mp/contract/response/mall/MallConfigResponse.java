package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 高级配置响应DTO
 * 对应 .NET MallController.MallConfig 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "高级配置响应")
public class MallConfigResponse {

    @JsonProperty("MallConfig")
    @Schema(description = "商场配置")
    private MallConfigDTO mallConfig;

    @JsonProperty("MallCardSetting")
    @Schema(description = "会员卡设置")
    private MallCardSettingDTO mallCardSetting;

    @JsonProperty("Productmodulelist")
    @Schema(description = "产品模块列表")
    private List<ProductModuleDTO> productmodulelist;

    @JsonProperty("ProductPackageList")
    @Schema(description = "产品包列表")
    private List<ProductPackageDto> productPackageList;

    @JsonProperty("Mid")
    @Schema(description = "商场ID")
    private Long mid;
}
