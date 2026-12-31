package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "HJServiceAggregation")
public class HJServiceAggregation extends BaseMallIdEntity {

    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;

    /**
     * 权重
     */
    @Field(value = "Rank")
    private Integer rank;

    /**
     * 分类类型枚举：ServiceTypeEnum 9种1~5 选择新增；6-9 添加新增；
     */
    @Field(value = "Type")
    private Integer type;
    /*订单权重*/
    @Field(value = "Orderank")
    private Integer orderank;
    /**
     * 是否平铺
     */
    @Field(value = "IsTile")
    private Boolean isTile;

    /**
     * 分类列表
     */
    @Field(value = "CategoryList")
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

    public List<AggregationItemModel> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<AggregationItemModel> categoryList) {
        this.categoryList = categoryList;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
