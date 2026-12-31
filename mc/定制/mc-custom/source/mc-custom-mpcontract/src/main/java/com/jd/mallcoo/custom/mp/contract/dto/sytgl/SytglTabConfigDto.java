package com.jd.mallcoo.custom.mp.contract.dto.sytgl;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

import java.util.List;

/**
 * 三亚太古里 Tab 配置 DTO（MP 查询返回，含内嵌子项）
 */
public class SytglTabConfigDto extends BaseEntityDto {

    @JsonProperty(value = "TabName")
    private String tabName;
    @JsonProperty(value = "SortWeight")
    private Integer sortWeight;
    @JsonProperty(value = "ItemList")
    private List<ItemDto> itemList;

    public String getTabName() {
        return tabName;
    }

    public void setTabName(String tabName) {
        this.tabName = tabName;
    }

    public Integer getSortWeight() {
        return sortWeight;
    }

    public void setSortWeight(Integer sortWeight) {
        this.sortWeight = sortWeight;
    }

    public List<ItemDto> getItemList() {
        return itemList;
    }

    public void setItemList(List<ItemDto> itemList) {
        this.itemList = itemList;
    }

    public static class ItemDto {
        @JsonProperty(value = "ID")
        private Long id;
        @JsonProperty(value = "ImageUrl")
        private String imageUrl;
        @JsonProperty(value = "Title")
        private String title;
        @JsonProperty(value = "SubTitle")
        private String subTitle;
        @JsonProperty(value = "Link")
        private String link;
        @JsonProperty(value = "SortWeight")
        private Integer sortWeight;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getImageUrl() {
            return imageUrl;
        }

        public void setImageUrl(String imageUrl) {
            this.imageUrl = imageUrl;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public String getSubTitle() {
            return subTitle;
        }

        public void setSubTitle(String subTitle) {
            this.subTitle = subTitle;
        }

        public String getLink() {
            return link;
        }

        public void setLink(String link) {
            this.link = link;
        }

        public Integer getSortWeight() {
            return sortWeight;
        }

        public void setSortWeight(Integer sortWeight) {
            this.sortWeight = sortWeight;
        }
    }
}
