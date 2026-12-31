package com.jd.paas.custom.api.contract.response.homepage;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 首页配置数据传输对象
 */
@Data
@ApiModel("首页配置数据传输对象")
public class HomePageConfigDTO {

    /**
     * 轮播图时长配置
     */
    @ApiModelProperty(value = "轮播图时长配置")
    private BannerDurationConfigDTO bannerDurationConfig;

    /**
     * 顶部轮播图列表
     */
    @ApiModelProperty(value = "顶部轮播图列表")
    private List<TopBannerDTO> topBannerList;

    /**
     * 腰部轮播广告列表
     */
    @ApiModelProperty(value = "腰部轮播广告列表")
    private List<MiddleBannerDTO> middleBannerList;

    /**
     * 金刚位列表
     */
    @ApiModelProperty(value = "金刚位列表")
    private List<KingKongButtonDTO> kingKongButtonList;

    /**
     * 横向列表导航列表
     */
    @ApiModelProperty(value = "横向列表导航列表")
    private List<HorizontalNavDTO> horizontalNavList;

    /**
     * 综合服务列表
     */
    @ApiModelProperty(value = "综合服务列表")
    private List<ComprehensiveServiceDTO> comprehensiveServiceList;

    /**
     * 通用固底列表
     */
    @ApiModelProperty(value = "通用固底列表")
    private List<BottomBarDTO> bottomBarList;

    /**
     * 轮播图时长配置数据传输对象
     */
    @Data
    @ApiModel("轮播图时长配置数据传输对象")
    public static class BannerDurationConfigDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "首页顶部轮播图轮播时长(秒)", example = "5")
        private Integer topBannerDuration;

        @ApiModelProperty(value = "首页腰部轮播图轮播时长(秒)", example = "5")
        private Integer middleBannerDuration;

        @ApiModelProperty(value = "创建人", example = "张三")
        private String creator;

        @ApiModelProperty(value = "创建时间", example = "2025-01-01 12:00:00")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime createTime;

        @ApiModelProperty(value = "更新人", example = "李四")
        private String updator;

        @ApiModelProperty(value = "更新时间", example = "2025-01-01 13:00:00")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime updateTime;
    }

    /**
     * 顶部轮播图数据传输对象
     */
    @Data
    @ApiModel("顶部轮播图数据传输对象")
    public static class TopBannerDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "缩略图地址", example = "https://example.com/image.jpg")
        private String thumbnailUrl;

        @ApiModelProperty(value = "主标题", example = "精选推荐")
        private String mainTitle;

        @ApiModelProperty(value = "副标题", example = "为您推荐优质商品")
        private String subTitle;

        @ApiModelProperty(value = "打开内容类型", example = "0")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址", example = "https://example.com/page")
        private String contentLink;

        @ApiModelProperty(value = "位置顺序", example = "1")
        private Integer sortOrder;
    }

    /**
     * 腰部轮播广告数据传输对象
     */
    @Data
    @ApiModel("腰部轮播广告数据传输对象")
    public static class MiddleBannerDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "缩略图地址", example = "https://example.com/image.jpg")
        private String thumbnailUrl;

        @ApiModelProperty(value = "打开内容类型", example = "0")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址", example = "https://example.com/page")
        private String contentLink;

        @ApiModelProperty(value = "位置顺序", example = "1")
        private Integer sortOrder;
    }

    /**
     * 金刚位数据传输对象
     */
    @Data
    @ApiModel("金刚位数据传输对象")
    public static class KingKongButtonDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "缩略图地址", example = "https://example.com/icon.png")
        private String thumbnailUrl;

        @ApiModelProperty(value = "按钮名称", example = "物业服务")
        private String buttonName;

        @ApiModelProperty(value = "打开内容类型", example = "0")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址", example = "https://example.com/page")
        private String contentLink;

        @ApiModelProperty(value = "位置顺序", example = "1")
        private Integer sortOrder;
    }

    /**
     * 横向列表导航数据传输对象
     */
    @Data
    @ApiModel("横向列表导航数据传输对象")
    public static class HorizontalNavDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "缩略图地址", example = "https://example.com/icon.png")
        private String thumbnailUrl;

        @ApiModelProperty(value = "按钮名称", example = "商户服务")
        private String buttonName;

        @ApiModelProperty(value = "打开内容类型", example = "0")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址", example = "https://example.com/page")
        private String contentLink;

        @ApiModelProperty(value = "位置顺序", example = "1")
        private Integer sortOrder;
    }

    /**
     * 综合服务数据传输对象
     */
    @Data
    @ApiModel("综合服务数据传输对象")
    public static class ComprehensiveServiceDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "缩略图地址", example = "https://example.com/icon.png")
        private String thumbnailUrl;

        @ApiModelProperty(value = "按钮名称", example = "生活服务")
        private String buttonName;

        @ApiModelProperty(value = "打开内容类型", example = "0")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址", example = "https://example.com/page")
        private String contentLink;

        @ApiModelProperty(value = "位置顺序", example = "1")
        private Integer sortOrder;
    }

    /**
     * 通用固底数据传输对象
     */
    @Data
    @ApiModel("通用固底数据传输对象")
    public static class BottomBarDTO {
        @ApiModelProperty(value = "主键ID", example = "1")
        private Long id;

        @ApiModelProperty(value = "缩略图地址", example = "https://example.com/icon.png")
        private String thumbnailUrl;

        @ApiModelProperty(value = "按钮名称", example = "我的订单")
        private String buttonName;

        @ApiModelProperty(value = "打开内容类型", example = "0")
        private Integer contentType;

        @ApiModelProperty(value = "链接地址", example = "https://example.com/page")
        private String contentLink;

        @ApiModelProperty(value = "位置顺序", example = "1")
        private Integer sortOrder;
    }
}
