package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.TuanGoodsDetailModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class TuanActivityDetailResultl {

    /**
     * 营销活动ID
     */
    @Schema(description = "营销活动ID")
    @JsonProperty("ID")
    private long ID;

    /**
     * 名称
     */
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    /**
     *
     */
    @Schema(description = "")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 标签名称
     */
    @Schema(description = "标签名称")
    @JsonProperty("TagName")
    private String tagName;

    /**
     * 活动分类
     */
    @Schema(description = "活动分类")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 活动商品限购类型
     */
    @Schema(description = "活动商品限购类型")
    @JsonProperty("LimitType")
    private Integer limitType;

    /**
     * 参加活动商品数量
     */
    @Schema(description = "参加活动商品数量")
    @JsonProperty("GoodsNumber")
    private int goodsNumber;

    /**
     * 创建时间
     */
    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private String createTime;

    /**
     * 状态
     */
    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    /**
     * 团购商品列表链接地址
     */
    @Schema(description = "团购商品列表链接地址")
    @JsonProperty("GoodsListUrl")
    private String goodsListUrl;

    /**
     * 参与活动商品列表
     */
    @Schema(description = "参与活动商品列表")
    @JsonProperty("GoodsList")
    private List<TuanGoodsDetailModel> goodsList;
}
