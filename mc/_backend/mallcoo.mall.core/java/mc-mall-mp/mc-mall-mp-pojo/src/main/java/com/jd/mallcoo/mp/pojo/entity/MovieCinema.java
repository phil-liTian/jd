package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.pojo.entity.common.CinemaConfig;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 网上售票电影院配置表
 */
@Data
@Document(collection = "MovieCinema")
public class MovieCinema implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 影院编码ID
     */
    @Field("CinemaID")
    private String cinemaID;

    /**
     * 影院配置类型(访问自己接口|0,访问webView|1)
     */
    @Field("MovieCinemaType")
    private Integer movieCinemaType;

    /**
     * 电影第三方接口类型，票务公司
     */
    @Field("MovieInterfaceType")
    private Integer movieInterfaceType;

    /**
     * 是否支持会员系统接口
     */
    @Field("IsSuportMemberAPI")
    private Boolean isSuportMemberAPI;

    /**
     * webView访问地址(只有配置类型为webview时才会有值)
     */
    @Field("WebViewUrl")
    private String webViewUrl;

    /**
     * 是否可以购买电影票
     */
    @Field("IsCanBuyTickets")
    private Boolean isCanBuyTickets;

    /**
     * 电影手续费列表
     */
    @Field("HandleFeeList")
    private List<Fee> handleFeeList;

    /**
     * 帮助图片地址
     */
    @Field("HelpPhotoUrl")
    private String helpPhotoUrl;

    /**
     * 票价折扣(单位:%,如果为0则不打折扣)
     */
    @Field("Discount")
    private Double discount;

    /**
     * 授权时间
     */
    @Field("ValidPeriod")
    private LocalDateTime validPeriod;

    /**
     * 影院配置信息(从第三方接口读取)
     */
    @Field("CinemaConfig")
    private CinemaConfig cinemaConfig;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 更新人id
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 更新人
     */
    @Field("UpdatorName")
    private String updatorName;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 影院合作商类型，0|暂无,1|鼎新,2|格瓦拉,3|金逸
     */
    @Field("PartnerType")
    private Integer partnerType;

    /**
     * 金逸区域编号
     */
    @Field("JinYiAreaNo")
    private String jinYiAreaNo;
}