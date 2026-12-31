package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 基础配置响应DTO
 * 对应 .NET MallController.BasicSetting 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "基础配置响应")
public class MallBasicSettingResponse {

    @JsonProperty("Mall")
    @Schema(description = "商场信息")
    private MallDTO mall;

    @JsonProperty("MallConfig")
    @Schema(description = "商场配置")
    private MallConfigDTO mallConfig;

    @JsonProperty("CouponConfig")
    @Schema(description = "卡券配置")
    private Object couponConfig;

    @JsonProperty("MallCardSetting")
    @Schema(description = "会员卡设置")
    private MallCardSettingDTO mallCardSetting;

    @JsonProperty("ProvinceList")
    @Schema(description = "省份列表")
    private List<RegionDto> provinceList;
}
