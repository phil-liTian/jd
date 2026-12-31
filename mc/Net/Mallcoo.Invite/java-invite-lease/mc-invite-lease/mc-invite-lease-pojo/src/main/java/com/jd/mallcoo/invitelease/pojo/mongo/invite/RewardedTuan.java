package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 奖励团购
 * @author mallcoo
 */
public class RewardedTuan {
    
    /**
     * 营销活动id
     */
    @Field("ID")
    private Long id;
    
    /**
     * 活动名称
     */
    @Field("Name")
    private String name;
    
    /**
     * 活动标签
     */
    @Field("TagName")
    private String tagName;
    
    /**
     * 活动商品数
     */
    @Field("GoodsNumber")
    private String goodsNumber;
    
    /**
     * 奖励数量
     */
    @Field("Count")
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