package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class GetConsumeCardListModel {

    /**
     * 促销活动类型【1、活动；2、优惠；3、团购】
     */
    @Schema(description = "促销活动类型【1、活动；2、优惠；3、团购】")
    @JsonProperty("ActType")
    private Integer actType = 3;

    /**
     * 分类名称
     */
    @Schema(description = "分类名称")
    @JsonProperty("PromotionGroup")
    private String promotionGroup;

    /**
     * 促销活动ID
     */
    @Schema(description = "促销活动ID")
    @JsonProperty("ActID")
    private Long actID;

    /**
     * 状态【1、未开始；2、进行中】
     */
    @Schema(description = "状态【1、未开始；2、进行中】")
    @JsonProperty("ActStatus")
    private Integer actStatus;

    /**
     * 团购类型【1、团购；2、拼团；3、秒杀】
     */
    @Schema(description = "团购类型【1、团购；2、拼团；3、秒杀】")
    @JsonProperty("TuanType")
    private Integer tuanType;

    /**
     * 名称
     */
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 支付类型【0、免费；1、积分；2、金额；3、混合】
     */
    @Schema(description = "支付类型【0、免费；1、积分；2、金额；3、混合】")
    @JsonProperty("PayType")
    private Integer payType;

    /**
     * 划线价【市场价】
     */
    @Schema(description = "划线价【市场价】")
    @JsonProperty("ScribePrice")
    private Double scribePrice;

    /**
     * 金额
     */
    @Schema(description = "金额")
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 积分
     */
    @Schema(description = "积分")
    @JsonProperty("Bonus")
    private Double bonus;

    /**
     * 开始时间
     */
    @Schema(description = "开始时间")
    @JsonProperty("StartTime")
    private String startTime;

    /**
     * 结束时间
     */
    @Schema(description = "结束时间")
    @JsonProperty("EndTime")
    private String endTime;

    /**
     * 详情地址
     */
    @Schema(description = "详情地址")
    @JsonProperty("Url")
    private String url;

    /**
     * 活动简介
     */
    @Schema(description = "活动简介")
    @JsonProperty("Article")
    private String article;

    /**
     * 活动规则
     */
    @Schema(description = "活动规则")
    @JsonProperty("Pact")
    private String pact;

    /**
     * 头图
     */
    @Schema(description = "头图")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 小图
     */
    @Schema(description = "小图")
    @JsonProperty("PhotoForList")
    private String photoForList;

    /**
     * 范围类型【1、全场通用；2、适合商户】
     */
    @Schema(description = "范围类型【1、全场通用；2、适合商户】")
    @JsonProperty("ScopeType")
    private Integer scopeType;

    /**
     * 商户集合
     */
    @Schema(description = "商户集合")
    @JsonProperty("ShopIDList")
    private List<Long> shopIDList;

    /**
     * 排序
     */
    @Schema(description = "排序")
    @JsonProperty("Sort")
    private Integer sort;
}
