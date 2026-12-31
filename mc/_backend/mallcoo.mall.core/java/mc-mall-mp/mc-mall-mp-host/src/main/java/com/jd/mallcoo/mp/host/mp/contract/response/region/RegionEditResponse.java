package com.jd.mallcoo.mp.host.mp.contract.response.region;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 编辑区域响应
 * 对应 .NET RegionController.RegionEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "编辑区域响应")
public class RegionEditResponse {

    @JsonProperty("IsAdd")
    @Schema(description = "是否新增")
    private Integer isAdd;

    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    @JsonProperty("RegionProvinceID")
    @Schema(description = "省份ID")
    private Long regionProvinceID;

    @JsonProperty("RegionCityID")
    @Schema(description = "城市ID")
    private Long regionCityID;

    @JsonProperty("RegionProvinceName")
    @Schema(description = "省份名称")
    private String regionProvinceName;

    @JsonProperty("RegionCityName")
    @Schema(description = "城市名称")
    private String regionCityName;

    @JsonProperty("Region")
    @Schema(description = "区域信息")
    private RegionDto region;
}
