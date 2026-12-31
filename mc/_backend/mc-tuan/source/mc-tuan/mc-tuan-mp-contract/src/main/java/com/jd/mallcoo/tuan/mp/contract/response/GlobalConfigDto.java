package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 全局配置
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class GlobalConfigDto extends BaseDTO {

    /**
     * 标识，直接用mallId
     */
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 列表页浏览模式
     */
    @JsonProperty("TuanListType")
    private Integer tuanListType;

    /**
     * 退款说明
     */
    @JsonProperty("RefundReadme")
    private String refundReadme;

    /**
     * 列表页显示已售罄
     */
    @JsonProperty("ShowSoldout")
    private boolean showSoldout;

    /**
     * 普通团购是否开启图形验证码
     */
    @JsonProperty("Captch")
    private boolean captch;

    /**
     * 秒杀团购是否开启图形验证码
     */
    @JsonProperty("CaptchForFlash")
    private boolean captchForFlash;

    /**
     * 拼团是否开启图形验证码
     */
    @JsonProperty("CaptchForGroup")
    private boolean captchForGroup;

    /**
     * 拼团是否支持混合支付
     */
    @JsonProperty("CanMixedPay")
    private boolean canMixedPay;

    /**
     * 最小抵现积分
     */
    @JsonProperty("MinDeductScore")
    private long minDeductScore;

    /**
     * 最小可抵扣金额(以分为单位)
     */
    @JsonProperty("MinDeductAmount")
    private long minDeductAmount;

    /**
     * 分享图片地址
     */
    @JsonProperty("SharePicture")
    private String sharePicture;

    /**
     * 分享标题
     */
    @JsonProperty("ShareTitle")
    private String shareTitle;

    /**
     * 分享内容
     */
    @JsonProperty("ShareContent")
    private String shareContent;

    /**
     * 是否开启买家留言
     */
    @JsonProperty("IsOpenBuyerMsg")
    private Boolean isOpenBuyerMsg;

    /**
     * 团购开始提醒，推送时间配置，以分为单位
     */
    @JsonProperty("PushMins")
    private int pushMins;

    /**
     * 团购头图展示类型
     */
    @JsonProperty("ImageShowType")
    private Integer imageShowType;

    /**
     * 分账配置
     */
    @JsonProperty("SharingConfig")
    private SharingConfigDto sharingConfig;
}