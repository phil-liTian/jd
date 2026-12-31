package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.SharingConfig;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 全局配置
 */
@EqualsAndHashCode(callSuper = true)
@Data
@Document(collection = "GlobalConfig")
public class GlobalConfig extends IncBaseEntity {

    /**
     * 标识，直接用mallId
     */
    @Field("MallID")
    private long mallID;

    /**
     * 列表页浏览模式
     */
    @Field("TuanListType")
    private Integer tuanListType;

    /**
     * 退款说明
     */
    @Field("RefundReadme")
    private String refundReadme;

    /**
     * 列表页显示已售罄
     */
    @Field("ShowSoldout")
    private boolean showSoldout;

    /**
     * 普通团购是否开启图形验证码
     */
    @Field("Captch")
    private boolean captch;

    /**
     * 秒杀团购是否开启图形验证码
     */
    @Field("CaptchForFlash")
    private boolean captchForFlash;

    /**
     * 拼团是否开启图形验证码
     */
    @Field("CaptchForGroup")
    private boolean captchForGroup;

    /**
     * 拼团是否支持混合支付
     */
    @Field("CanMixedPay")
    private boolean canMixedPay;

    /**
     * 最小抵现积分
     */
    @Field("MinDeductScore")
    private long minDeductScore;

    /**
     * 最小可抵扣金额(以分为单位)
     */
    @Field("MinDeductAmount")
    private long minDeductAmount;

    /**
     * 分享图片地址
     */
    @Field("SharePicture")
    private String sharePicture;

    /**
     * 分享标题
     */
    @Field("ShareTitle")
    private String shareTitle;

    /**
     * 分享内容
     */
    @Field("ShareContent")
    private String shareContent;

    /**
     * 是否开启买家留言
     */
    @Field("IsOpenBuyerMsg")
    private Boolean isOpenBuyerMsg;

    /**
     * 团购开始提醒，推送时间配置，以分为单位
     */
    @Field("PushMins")
    private int pushMins;

    /**
     * 团购头图展示类型
     */
    @Field("ImageShowType")
    private Integer imageShowType;

    /**
     * 分账配置
     */
    @Field("SharingConfig")
    private SharingConfig sharingConfig;
}