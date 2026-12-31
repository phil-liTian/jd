package com.jd.mallcoo.mp.pojo.entity.common;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 影院配置表
 */
@Data
@Document(collection = "CinemaConfig")
public class CinemaConfig {

    /**
     * 配置ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 影院ID
     */
    @Field("CinemaID")
    private String cinemaID;

    /**
     * 影院名称
     */
    @Field("CinemaName")
    private String cinemaName;

    /**
     * 单笔网购限制张数（单次最多能购买多少张票）
     */
    @Field("BuyNumLimit")
    private int buyNumLimit;

    /**
     * 手续费
     */
    @Field("HandleFee")
    private BigDecimal handleFee;

    /**
     * 最多能获取场次天数
     */
    @Field("PlayPeriod")
    private int playPeriod;

    /**
     * 开场前多少分钟内不允许退票
     */
    @Field("ForbidRefundMin")
    private int forbidRefundMin;

    /**
     * 是否开通网购 0—不开通 1—开通
     */
    @Field("CanWebBuy")
    private int canWebBuy = 1;

    /**
     * 是否允许非会员预定  0—不能 1—能
     */
    @Field("CanBooking")
    private int canBooking = 1;

    /**
     * 是否允许非会员预定  0—不能 1—能
     */
    @Field("AllCanBooking")
    private int allCanBooking = 1;

    /**
     * 每次最多能够预订的张数
     */
    @Field("PerCanBooking")
    private int perCanBooking;

    /**
     * 网购预订必填项—姓名是否必填 0,1
     */
    @Field("MustName")
    private int mustName = 0;

    /**
     * 网购预订必填项—手机是否必填 0,1
     */
    @Field("MustPhone")
    private int mustPhone = 1;

    /**
     * 开场前不允许预订的时间 （分）
     */
    @Field("NoBookingMin")
    private int noBookingMin = 30;

    /**
     * 能否网上购票
     */
    @Field("CanBuy")
    private int canBuy = 1;

    /**
     * 开场前不允许网购的时间(分)
     */
    @Field("NoBuyMin")
    private int noBuyMin = 30;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
