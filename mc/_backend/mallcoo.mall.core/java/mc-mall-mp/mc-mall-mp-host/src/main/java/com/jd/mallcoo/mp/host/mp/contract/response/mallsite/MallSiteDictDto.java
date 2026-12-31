package com.jd.mallcoo.mp.host.mp.contract.response.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场站点字典DTO
 * 对应 .NET MallSiteController.MallSiteDict 数据
 */
@Data
@Schema(description = "商场站点字典信息")
public class MallSiteDictDto {

    @Schema(description = "站点ID")
    private Long id;

    @Schema(description = "站点编码")
    private String siteCode;

    @Schema(description = "站点名称")
    private String siteName;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "站点类型")
    private Integer siteType;

    @Schema(description = "站点URL")
    private String siteUrl;

    @Schema(description = "站点图标")
    private String siteIcon;

    @Schema(description = "排序序号")
    private Integer sortOrder;

    @Schema(description = "状态：1-启用，0-禁用")
    private Integer status;

    @Schema(description = "创建时间")
    private String createTime;

    @Schema(description = "更新时间")
    private String updateTime;

    @Schema(description = "扩展属性列表")
    private List<MallSiteAttributeDto> attributes;

    /**
     * 站点扩展属性DTO
     */
    @Data
    @Schema(description = "站点扩展属性")
    public static class MallSiteAttributeDto {

        @Schema(description = "属性键")
        private String attributeKey;

        @Schema(description = "属性值")
        private String attributeValue;
    }
}
