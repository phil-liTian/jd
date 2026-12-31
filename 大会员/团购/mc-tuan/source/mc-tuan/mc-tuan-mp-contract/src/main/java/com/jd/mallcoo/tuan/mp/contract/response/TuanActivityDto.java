package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.GoodsLimitType;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Map;

/**
 * 营销活动
 */
@Data
public class TuanActivityDto extends BaseDTO {


    @Schema(description = "主键ID")
    @JsonProperty("Id")
    private long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     *
     */
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 活动分类
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 活动分类
     */
    @JsonProperty("TypeDesc")
    private String typeDesc;

    /**
     * 标签名称
     */
    @JsonProperty("TagName")
    private String tagName;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 状态
     */
    @JsonProperty("StatusDesc")
    private String statusDesc;

    /**
     * 参加活动商品数量
     */
    @JsonProperty("GoodsNumber")
    private int goodsNumber;

    /**
     * 商品参与活动类型
     */
    @JsonProperty("GoodsJoinType")
    private Integer goodsJoinType;

    /**
     * 团购商品限购种类
     */
    @JsonProperty("KindLimit")
    private int kindLimit;

    /**
     * 商品限购类型
     */
    @JsonProperty("GoodsLimitType")
    private Integer goodsLimitType;

    /**
     * 团购商品限购机会
     */
    @JsonProperty("ChanceLimit")
    private int chanceLimit;

    /**
     * 额外机会说明
     */
    @JsonProperty("ExtraChanceDesc")
    private String extraChanceDesc;

    /**
     * 版本号
     */
    @JsonProperty("Version")
    private int version;

    @JsonProperty("Extended")
    private Map<String, Object> extended;

    /**
     * 获取规则说明的方法
     */
    public String getDescription() {
        String desc = "";
        if (goodsLimitType == GoodsLimitType.BuyChance.getCode()) {
            desc = String.format("【%s】活动商品，您可以任意选购%d件", tagName, chanceLimit);
        } else {
            desc = String.format("【%s】活动商品，您可以任意选购%d种", tagName, kindLimit);
        }
        return desc;
    }
}