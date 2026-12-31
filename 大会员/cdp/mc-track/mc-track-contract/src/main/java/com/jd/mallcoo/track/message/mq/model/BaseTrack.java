package com.jd.mallcoo.track.message.mq.model;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.track.message.mq.enums.TrackMarkType;
import lombok.Data;

import java.util.Date;

/**
 * 埋点基础模型类，定义埋点数据的通用字段。
 * <p>包含推广渠道、用户信息、地理位置、时间等基础信息。</p>
 */
@Data
public class BaseTrack {

    /**
     * 推广渠道：1-广点通，2-微信朋友圈，3-公众号
     */
    @JsonProperty("PromotionChannel")
    private String PromotionChannel;

    /**
     * 渠道名称
     */
    @JsonProperty("AppName")
    private String AppName;

    /**
     * 应用容器的来源
     */
    @JsonProperty("ContainerSource")
    private Long ContainerSource;

    /**
     * 应用数据来源
     */
    @JsonProperty("Source")
    private Long Source;

    /**
     * 上一页应用数据来源
     */
    @JsonProperty("PreSource")
    private Long PreSource;

    /**
     * 用户与应用绑定唯一标识
     */
    @JsonProperty("UUID")
    private String UUID;

    /**
     * 登录用户 ID
     */
    @JsonProperty("UserID")
    private Long UserID;

    /**
     * 地理位置
     */
    @JsonProperty("Loc")
    private Loc Loc;

    /**
     * 城市名称
     */
    @JsonProperty("City")
    private String City;

    /**
     * 商城 ID
     */
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 店铺 ID
     */
    @JsonProperty("ShopID")
    private Long ShopID;

    /**
     * 绑定的 ID
     */
    @JsonProperty("RefID")
    private String RefID;

    /**
     * 绑定的名称
     */
    @JsonProperty("RefName")
    private String RefName;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("CreateTime")
    private Date CreateTime;

    /**
     * 标识类型
     */
    @JsonProperty("Type")
    private TrackMarkType Type;

    /**
     * 标识内容
     */
    @JsonProperty("Mark")
    private String Mark;

    /**
     * 上一页标识
     */
    @JsonProperty("PreMark")
    private String PreMark;

    /**
     * 手机品牌
     */
    @JsonProperty("MobileBrand")
    private String MobileBrand;

    /**
     * 手机系统版本
     */
    @JsonProperty("MobileSysVersion")
    private String MobileSysVersion;

    /**
     * 小程序场景值
     */
    @JsonProperty("PathScene")
    private Long PathScene;

    /**
     * 应用 ID
     */
    @JsonProperty("AppId")
    private String AppId;

    /**
     * 应用名称
     */
    @JsonProperty("AppsName")
    private String AppsName;

}
