package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class Xtd3SaveCategoryRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "分类ID，0表示新增")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "分类名称")
    private String name;

    @JsonProperty("Icon")
    @ApiModelProperty(value = "分类icon图片地址")
    private String icon;

    @JsonProperty("Sort")
    @ApiModelProperty(value = "排序")
    private Integer sort;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用")
    private Integer status;

    @JsonProperty("Icons")
    @ApiModelProperty(value = "按卡级 icon 列表（按卡级模式时传；统一图模式传 null）")
    private List<CardLevelImageItem> icons;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getIcon() { return icon; }
    public void setIcon(String icon) { this.icon = icon; }
    public Integer getSort() { return sort; }
    public void setSort(Integer sort) { this.sort = sort; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public List<CardLevelImageItem> getIcons() { return icons; }
    public void setIcons(List<CardLevelImageItem> icons) { this.icons = icons; }

    /** 卡级-图片（分类 icon 按卡级配置） */
    public static class CardLevelImageItem {
        @JsonProperty("CardLevelID")
        @ApiModelProperty(value = "卡级编码")
        private String cardLevelID;

        @JsonProperty("Image")
        @ApiModelProperty(value = "图片地址")
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }
}
