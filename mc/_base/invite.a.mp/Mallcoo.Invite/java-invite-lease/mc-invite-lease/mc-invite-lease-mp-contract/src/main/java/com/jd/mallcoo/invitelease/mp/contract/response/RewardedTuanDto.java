package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 奖励团购DTO
 * @author mallcoo
 */
@Schema(description = "奖励团购DTO")
public class RewardedTuanDto extends BaseDTO {

    @Schema(description = "营销活动id")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "活动名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "活动标签")
    @JsonProperty("TagName")
    private String tagName;

    @Schema(description = "活动商品数")
    @JsonProperty("GoodsNumber")
    private String goodsNumber;

    @Schema(description = "奖励数量")
    @JsonProperty("Count")
    private Integer count;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public String getGoodsNumber() {
        return goodsNumber;
    }

    public void setGoodsNumber(String goodsNumber) {
        this.goodsNumber = goodsNumber;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}