package com.jd.mallcoo.mp.mp.contract.response.home;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 首页索引响应
 * 对应 .NET 版本首页返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "首页索引响应")
public class HomeIndexResponse {

    /**
     * 重定向URL
     */
    @Schema(description = "重定向URL")
    private String redirect;

    /**
     * 运营中心URL
     */
    @Schema(description = "运营中心URL")
    private String url1;

    /**
     * WiFi管理URL
     */
    @Schema(description = "WiFi管理URL")
    private String url2;

    /**
     * 数据通设备管理URL
     */
    @Schema(description = "数据通设备管理URL")
    private String url3;

    /**
     * 探针设备管理URL
     */
    @Schema(description = "探针设备管理URL")
    private String url4;

    /**
     * 蓝牙设备管理URL
     */
    @Schema(description = "蓝牙设备管理URL")
    private String url5;

    /**
     * 猫眼商场运营分析URL
     */
    @Schema(description = "猫眼商场运营分析URL")
    private String url6;

    /**
     * 消费者画像URL
     */
    @Schema(description = "消费者画像URL")
    private String url7;

    /**
     * 店铺分析URL
     */
    @Schema(description = "店铺分析URL")
    private String url8;

    /**
     * 活动平台URL
     */
    @Schema(description = "活动平台URL")
    private String url10;

    /**
     * 接口监控URL
     */
    @Schema(description = "接口监控URL")
    private String url11;

    /**
     * 用户配置URL
     */
    @Schema(description = "用户配置URL")
    private String url12;

    /**
     * 服务市场URL
     */
    @Schema(description = "服务市场URL")
    private String url13;

    /**
     * OA工作群组URL
     */
    @Schema(description = "OA工作群组URL")
    private String url14;

    /**
     * IMS智能营销URL
     */
    @Schema(description = "IMS智能营销URL")
    private String url15;

    /**
     * 文档平台URL
     */
    @Schema(description = "文档平台URL")
    private String url16;

    /**
     * 商城产品URL
     */
    @Schema(description = "商城产品URL")
    private String url17;

    /**
     * 本地DSP授权URL
     */
    @Schema(description = "本地DSP授权URL")
    private String url18;

    /**
     * 洞察地图URL
     */
    @Schema(description = "洞察地图URL")
    private String urlDongchaditu;

    /**
     * 是否显示洞察
     */
    @Schema(description = "是否显示洞察")
    private Boolean isShowDongCha;

    /**
     * 新闻列表
     */
    @Schema(description = "新闻列表")
    private List<?> newsList;

    /**
     * 用户名
     */
    @Schema(description = "用户名")
    private String userName;

    /**
     * 用户头像
     */
    @Schema(description = "用户头像")
    private String avatar;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场站点列表
     */
    @Schema(description = "商场站点列表")
    private List<?> mallSiteList;

    /**
     * 发布平台列表
     */
    @Schema(description = "发布平台列表")
    private List<?> publishPlatform;

    /**
     * 错误信息
     */
    @Schema(description = "错误信息")
    private String error;
}
