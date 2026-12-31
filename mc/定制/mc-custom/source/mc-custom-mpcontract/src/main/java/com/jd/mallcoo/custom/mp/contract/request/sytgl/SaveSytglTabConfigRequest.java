package com.jd.mallcoo.custom.mp.contract.request.sytgl;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 三亚太古里 保存 Tab 配置请求（全量覆盖提交）
 */
public class SaveSytglTabConfigRequest extends BaseMallIDRequest {

    @JsonProperty(value = "TabList")
    private List<TabInfo> tabList;

    public List<TabInfo> getTabList() {
        return tabList;
    }

    public void setTabList(List<TabInfo> tabList) {
        this.tabList = tabList;
    }

    public static class TabInfo {
        @JsonProperty(value = "ID")
        private long id;
        @JsonProperty(value = "TabName")
        private String tabName;
        @JsonProperty(value = "ItemList")
        private List<ItemInfo> itemList;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public String getTabName() {
            return tabName;
        }

        public void setTabName(String tabName) {
            this.tabName = tabName;
        }

        public List<ItemInfo> getItemList() {
            return itemList;
        }

        public void setItemList(List<ItemInfo> itemList) {
            this.itemList = itemList;
        }
    }

    public static class ItemInfo {
        @JsonProperty(value = "ID")
        private long id;
        @JsonProperty(value = "ImageUrl")
        private String imageUrl;
        @JsonProperty(value = "Title")
        private String title;
        @JsonProperty(value = "SubTitle")
        private String subTitle;
        @JsonProperty(value = "Link")
        private String link;

        public long getId() {
            return id;
        }

        public void setId(long id) {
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
    }
}
