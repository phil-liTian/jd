package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3QueryRightsPageRequest extends BaseMallIDRequest {

    @JsonProperty("Name")
    @ApiModelProperty(value = "权益名称（精确匹配，可选）")
    private String name;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用，可选")
    private Integer status;

    @JsonProperty("DisplayType")
    @ApiModelProperty(value = "展示期限类型：1长期 2时间段，可选")
    private Integer displayType;

    @JsonProperty("CardLevelID")
    @ApiModelProperty(value = "卡级编码，可选（按卡级筛选适配权益）")
    private String cardLevelID;

    @JsonProperty("CategoryID")
    @ApiModelProperty(value = "所属分类ID，可选")
    private Long categoryID;

    @JsonProperty("IsFeatured")
    @ApiModelProperty(value = "是否精选：true只查精选 false只查非精选 不传查全部")
    private Boolean isFeatured;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public Long getCategoryID() { return categoryID; }
    public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
    public Boolean getIsFeatured() { return isFeatured; }
    public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}
