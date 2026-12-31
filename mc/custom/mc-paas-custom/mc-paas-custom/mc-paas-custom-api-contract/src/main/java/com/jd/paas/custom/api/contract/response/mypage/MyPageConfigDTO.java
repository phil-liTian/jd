package com.jd.paas.custom.api.contract.response.mypage;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

/**
 * "我的"页配置响应
 */
@Data
@ApiModel("我的页配置响应")
public class MyPageConfigDTO {

    /**
     * 腰部轮播图配置列表
     */
    @ApiModelProperty(value = "腰部轮播图配置列表")
    private List<MiddleBannerItemDTO> middleBanners;

    /**
     * 列表导航配置列表
     */
    @ApiModelProperty(value = "列表导航配置列表")
    private List<NavigationItemDTO> navigations;

    /**
     * 客服信息配置
     */
    @ApiModelProperty(value = "客服信息配置")
    private CustomerServiceConfigDTO customerService;

    /**
     * 腰部轮播图项DTO
     */
    @Data
    @ApiModel("腰部轮播图项")
    public static class MiddleBannerItemDTO {
        @ApiModelProperty(value = "主键ID")
        private Long id;

        @ApiModelProperty(value = "缩略图地址")
        private String thumbnailUrl;

        @ApiModelProperty(value = "打开内容类型: 0-无, 1-自定义链接, 2-小程序跳转")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址")
        private String contentLink;

        @ApiModelProperty(value = "小程序配置")
        private MiniProgramConfigDTO miniProgramConfig;

        @ApiModelProperty(value = "位置顺序")
        private Integer sortOrder;
    }

    /**
     * 列表导航项DTO
     */
    @Data
    @ApiModel("列表导航项")
    public static class NavigationItemDTO {
        @ApiModelProperty(value = "主键ID")
        private Long id;

        @ApiModelProperty(value = "缩略图地址")
        private String thumbnailUrl;

        @ApiModelProperty(value = "按钮名称")
        private String buttonName;

        @ApiModelProperty(value = "打开内容类型: 0-无, 1-自定义链接, 2-小程序跳转")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址")
        private String contentLink;

        @ApiModelProperty(value = "小程序配置")
        private MiniProgramConfigDTO miniProgramConfig;

        @ApiModelProperty(value = "位置顺序")
        private Integer sortOrder;
    }

    /**
     * 客服信息配置DTO
     */
    @Data
    @ApiModel("客服信息配置")
    public static class CustomerServiceConfigDTO {
        @ApiModelProperty(value = "客服电话")
        private String servicePhone;

        @ApiModelProperty(value = "工作时间")
        private String workingHours;
    }

    /**
     * 小程序配置DTO
     */
    @Data
    @ApiModel("小程序配置")
    public static class MiniProgramConfigDTO {
        @ApiModelProperty(value = "小程序AppId")
        private String appId;

        @ApiModelProperty(value = "页面路径")
        private String pagePath;

        @ApiModelProperty(value = "额外参数")
        private String extraData;
    }
}
