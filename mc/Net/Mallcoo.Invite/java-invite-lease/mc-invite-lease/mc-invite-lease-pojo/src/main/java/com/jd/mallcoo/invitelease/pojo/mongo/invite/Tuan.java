package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 团购
 * @author mallcoo
 */
public class Tuan {
    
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
     * 商场id
     */
    @Field("MallId")
    private Long mallId;
    
    /**
     * 活动规则
     */
    @Field("Type")
    private Integer type;
    
    /**
     * 活动规则描述
     */
    @Field("txtType")
    private String txtType;
    
    /**
     * 奖励数量
     */
    @Field("Count")
    private Integer count;
    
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

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTxtType() {
        return txtType;
    }

    public void setTxtType(String txtType) {
        this.txtType = txtType;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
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
}