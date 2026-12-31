package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class GetSearchConfigResponse {

    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 类型:
     * 1：商户【主题】
     * 2：商户分类【标签】
     * 3：商户【图例】 比1/2 多了 image
     * 4：【二级分类】 比3多了 二级业态ID及名称
     * 5：【三级主题】 比3多了 二级业态ID及名称
     */
    @ApiModelProperty(value = "类型:1：商户【主题】 *2：商户分类【标签】 * 3：商户【图例】 * 4：【二级分类/业态内容】  * 5：【三级主题】 ")
    private Integer type;

    /**
     * 名称 / 说明
     */
    @ApiModelProperty(value = "名称 / 说明")
    private String name;

    /**
     * 图片
     */
    @ApiModelProperty(value = "图片")
    private String image;

    //
    // 摘要:
    //     业态ID 二级
    @ApiModelProperty(value = "业态ID 二级")
    private int subCommercialTypeID;

    //
    // 摘要:
    //     业态名称 二级
    @ApiModelProperty(value = "业态名称 二级")
    private String subCommercialTypeName;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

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
}
