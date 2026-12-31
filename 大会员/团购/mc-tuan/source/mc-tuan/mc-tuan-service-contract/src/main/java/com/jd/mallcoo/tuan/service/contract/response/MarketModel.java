package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 活动促销返回
 */
@Data
public class MarketModel {

    /**
     * 促销活动类型【1、活动；2、优惠；3、团购】
     */
    @Schema(description = "促销活动类型【1、活动；2、优惠；3、团购】")
    @JsonProperty("ActType")
    private Integer actType = 3;

    /**
     * 促销活动ID
     */
    @Schema(description = "促销活动ID")
    @JsonProperty("ActID")
    private Long actID;

    /**
     * 类型团购时使用【1、团购；2、拼团；3、秒杀】
     */
    @Schema(description = "类型团购时使用【1、团购；2、拼团；3、秒杀】")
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
     * 图片
     */
    @Schema(description = "图片")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 排序
     */
    @Schema(description = "排序")
    @JsonProperty("Sort")
    private Integer sort;
}
