package com.jd.mallcoo.custom.pojo.mongo.custom.sytgl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 三亚太古里 MP Tab 配置（Tab 主档 + 内嵌子项列表）
 */
@Document(collection = "SytglMpTab")
@CompoundIndexes({
        @CompoundIndex(name = "idx_sytgl_tab_mallid_isdel_sortweight",
                def = "{'MallID': 1, 'IsDel': 1, 'SortWeight': 1}")
})
public class SytglMpTab extends BaseMallIdEntity {

    @Field(value = "TabName")
    private String tabName;

    @Field(value = "SortWeight")
    private Integer sortWeight;

    @Field(value = "ItemList")
    private List<Item> itemList;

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

    public List<Item> getItemList() {
        return itemList;
    }

    public void setItemList(List<Item> itemList) {
        this.itemList = itemList;
    }

    /**
     * Tab 子项（内嵌）
     */
    public static class Item {
        @Field(value = "Id")
        private Long id;
        @Field(value = "ImageUrl")
        private String imageUrl;
        @Field(value = "Title")
        private String title;
        @Field(value = "SubTitle")
        private String subTitle;
        @Field(value = "Link")
        private String link;
        @Field(value = "SortWeight")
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
