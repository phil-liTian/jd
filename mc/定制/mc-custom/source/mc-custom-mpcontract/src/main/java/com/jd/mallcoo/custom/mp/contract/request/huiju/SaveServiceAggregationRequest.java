package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.AggregationItemModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class SaveServiceAggregationRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /*内容标题*/
    @ApiModelProperty(value = "内容标题")
    private String title;

    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    /*订单权重*/
    @ApiModelProperty(value = "订单权重")
    private Integer orderank;
    /**
     * 是否平铺
     */
    @ApiModelProperty(value = "是否平铺")
    private Boolean isTile;

    /*类型*/
    @ApiModelProperty(value = "类型")
    private Integer type;

    /*明细分类列表*/
    @ApiModelProperty(value = "明细分类列表")
    private List<AggregationItemModel> categoryList;

    public Integer getOrderank() {
        return orderank;
    }

    public void setOrderank(Integer orderank) {
        this.orderank = orderank;
    }

    public Boolean getTile() {
        return isTile;
    }

    public void setTile(Boolean tile) {
        isTile = tile;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public List<AggregationItemModel> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<AggregationItemModel> categoryList) {
        this.categoryList = categoryList;
    }
}
