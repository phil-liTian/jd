package com.jd.mallcoo.custom.pojo.mongo.custom.henglong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;


/**
 * 商户 主题、标题、图例
 */
@Document(collection = "HLShopThemeImageTag")
public class HLShopThemeImageTag extends BaseMallIdEntity {

    /**
     * 类型:
     * 1：商户【主题名称】
     * 2：商户分类【标签】
     * 3：商户【图例】 比1/2 多了 image
     * 4：【二级分类】 比3多了 二级业态ID及名称
     * 5：【三级主题】 比3多了 二级业态ID及名称
     */
    @Field(value = "Type")
    private Integer type ;

    /**
     * 名称 / 说明
     */
    @Field(value = "Name")
    private String name;

    /**
     * 图片
     */
    @Field(value = "Image")
    private String image;

    //
    // 摘要:
    //     业态ID 二级
    @Field(value = "SubCommercialTypeID")
    private int subCommercialTypeID;

    //
    // 摘要:
    //     业态名称 二级
    @Field(value = "SubCommercialTypeName")
    private String subCommercialTypeName;

    /**
     * 状态 值为1表示启用，值为2表示停用
     */
    @Field(value = "Status")
    private Integer status ;


    /**
     * 权重
     */
    @Field(value = "Rank")
    private Integer rank ;


    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public int getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(int subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }
}
