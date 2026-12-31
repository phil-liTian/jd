package com.jd.paas.custom.api.contract.response.formatcontent;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

/**
 * 业态详情DTO
 */
@Data
@ApiModel("业态详情")
public class FormatContentDetailDTO {

    /**
     * 业态ID
     */
    @ApiModelProperty(value = "业态ID")
    private Long id;

    /**
     * 主标题
     */
    @ApiModelProperty(value = "主标题")
    private String mainTitle;

    /**
     * 背景图
     */
    @ApiModelProperty(value = "背景图")
    private String backgroundImage;

    /**
     * 简介标题
     */
    @ApiModelProperty(value = "简介标题")
    private String introTitle;

    /**
     * 简介说明
     */
    @ApiModelProperty(value = "简介说明")
    private String introDescription;

    /**
     * 组图模块列表
     */
    @ApiModelProperty(value = "组图模块列表")
    private List<ImageGroupDTO> imageGroups;

    /**
     * 组图模块DTO
     */
    @Data
    @ApiModel("组图模块")
    public static class ImageGroupDTO {
        @ApiModelProperty(value = "组图模块ID")
        private Long id;

        @ApiModelProperty(value = "模块名称")
        private String moduleName;

        @ApiModelProperty(value = "轮播时长(秒)")
        private Integer carouselDuration;

        @ApiModelProperty(value = "位置顺序")
        private Integer sortOrder;

        @ApiModelProperty(value = "图片项列表")
        private List<ImageGroupItemDTO> items;
    }

    /**
     * 组图项DTO
     */
    @Data
    @ApiModel("组图项")
    public static class ImageGroupItemDTO {
        @ApiModelProperty(value = "图片项ID")
        private Long id;

        @ApiModelProperty(value = "缩略图地址")
        private String thumbnailUrl;

        @ApiModelProperty(value = "打开内容类型: 0-无, 1-自定义链接, 2-小程序跳转")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址")
        private String contentLink;

        @ApiModelProperty(value = "小程序配置")
        private FormatMiniProgramConfigDTO miniProgramConfig;

        @ApiModelProperty(value = "位置顺序")
        private Integer sortOrder;
    }

    /**
     * 业态小程序配置DTO
     */
    @Data
    @ApiModel("业态小程序配置")
    public static class FormatMiniProgramConfigDTO {
        @ApiModelProperty(value = "小程序AppId")
        private String appId;

        @ApiModelProperty(value = "页面路径")
        private String pagePath;

        @ApiModelProperty(value = "额外参数")
        private String extraData;
    }
}
