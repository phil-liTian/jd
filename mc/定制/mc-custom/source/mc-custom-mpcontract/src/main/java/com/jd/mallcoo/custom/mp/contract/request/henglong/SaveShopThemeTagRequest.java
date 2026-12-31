package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class SaveShopThemeTagRequest extends BaseMallIDRequest {
    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 类型:
     * 1：商户【主题】
     * 2：商户分类【标签】
     * 3：商户【图例】
     * 4：【二级分类】
     * 5：【三级主题】
     */
    @ApiModelProperty(value = "类型")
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
    @ApiModelProperty(value = "业态ID")
    private int subCommercialTypeID;

    //
    // 摘要:
    //     业态名称 二级
    @ApiModelProperty(value = "业态名称")
    private String subCommercialTypeName;

    /**
     * 状态 值为1表示启用，值为2表示停用
     */
    @ApiModelProperty(value = "状态")
    private Integer status;

    /**
     * 权重
     */
    @ApiModelProperty(value = "Rank")
    private Integer rank;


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
