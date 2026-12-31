package com.jd.mallcoo.custom.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;
import java.util.List;

/**
 * 一级业态分类 DTO（C端）
 * CategoryID=0 为"全部"汇总项
 */
@ApiModel("一级业态分类")
public class ShopCategoryCountDto implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 一级业态ID，0 表示"全部"
     */
    @ApiModelProperty("一级业态ID，0表示全部")
    @JsonProperty("CategoryID")
    private Integer categoryID;

    /**
     * 一级业态名称
     */
    @ApiModelProperty("一级业态名称")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 该业态下的商户数量
     */
    @ApiModelProperty("商户数量")
    @JsonProperty("Count")
    private long count;

    /**
     * 增值服务清单
     */
    @ApiModelProperty("增值服务清单")
    @JsonProperty("ValueServices")
    private List<String> valueServices;

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public List<String> getValueServices() {
        return valueServices;
    }

    public void setValueServices(List<String> valueServices) {
        this.valueServices = valueServices;
    }
}