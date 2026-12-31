package com.jd.mallcoo.mp.host.mp.contract.response.weixinshare;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 微信分享应用编辑响应
 */
@Data
@Schema(description = "微信分享应用编辑响应")
public class WeixinShareAppEditResponse {

    @Schema(description = "微信分享应用模型")
    private WeixinShareAppDto model;

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

    @Schema(description = "商场名称")
    private String mallName;

    @Schema(description = "项目配置列表")
    private List<PrjConfigDto> prjConfigList;

    @Schema(description = "首选商场列表")
    private List<FirstMallDto> firstMallList;

    @Schema(description = "项目配置ID")
    private Integer prjConfigID;

    /**
     * 微信分享应用DTO
     */
    @Data
    @Schema(description = "微信分享应用信息")
    public static class WeixinShareAppDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "商场ID")
        private Long mallID;

        @Schema(description = "应用商场ID")
        private Long appMallID;

        @Schema(description = "项目配置ID")
        private Long prjConfigID;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "AppID")
        private String appID;

        @Schema(description = "AppSecret")
        private String appSecret;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;

        @Schema(description = "更新时间")
        private String updateTime;
    }

    /**
     * 商场简单信息DTO
     */
    @Data
    @Schema(description = "商场简单信息")
    public static class MallSimpleDto {
        @Schema(description = "商场ID")
        private Long id;

        @Schema(description = "商场名称")
        private String name;
    }

    /**
     * 项目配置DTO
     */
    @Data
    @Schema(description = "项目配置信息")
    public static class PrjConfigDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "商场ID")
        private Long mallID;
    }

    /**
     * 首选商场DTO
     */
    @Data
    @Schema(description = "首选商场信息")
    public static class FirstMallDto {
        @Schema(description = "商场ID")
        private Long id;

        @Schema(description = "商场名称")
        private String name;
    }
}
