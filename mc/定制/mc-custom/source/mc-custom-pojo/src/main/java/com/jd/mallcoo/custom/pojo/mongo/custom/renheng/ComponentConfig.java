package com.jd.mallcoo.custom.pojo.mongo.custom.renheng;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-12
 */
@Document(collection = "RenHengComponentConfig")
public class ComponentConfig extends BaseMallIdEntity {
    /**
     * 组合banner
     */
    @Field(value = "CombinedBanners")
    private List<CombinedBannerInfo> combinedBanners;
    /**
     * icon
     */
    @Field(value = "Icons")
    private  List<ImageTextInfo> icons;

    public static  class  CombinedBannerInfo{
        /**
         * 组合名称
         */
        @Field(value = "Name")
        private String name;
        /**
         * banners
         */
        @Field(value = "Banners")
        private List<ImageTextInfo> banners;

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public List<ImageTextInfo> getBanners() {
            return banners;
        }

        public void setBanners(List<ImageTextInfo> banners) {
            this.banners = banners;
        }
    }
    public static  class ImageTextInfo{
        /**
         * url
         */
        @Field(value = "Url")
         private String url;
        /**
         * 标题
         */
        @Field(value = "Title")
         private String title;
        /**
         * 选择链接组件的ID
         */
         @Field(value = "SystemId")
         private String systemId;
        /**
         * 图片
         */
         @Field(value = "Picture")
         private String picture;
        /**
         * 组件描述
         */
        @Field(value = "SystemDesc")
        private String systemDesc;

        public String getSystemDesc() {
            return systemDesc;
        }

        public void setSystemDesc(String systemDesc) {
            this.systemDesc = systemDesc;
        }

        public String getUrl() {
            return url;
        }

        public void setUrl(String url) {
            this.url = url;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public String getSystemId() {
            return systemId;
        }

        public void setSystemId(String systemId) {
            this.systemId = systemId;
        }

        public String getPicture() {
            return picture;
        }

        public void setPicture(String picture) {
            this.picture = picture;
        }
    }

    public List<CombinedBannerInfo> getCombinedBanners() {
        return combinedBanners;
    }

    public void setCombinedBanners(List<CombinedBannerInfo> combinedBanners) {
        this.combinedBanners = combinedBanners;
    }

    public List<ImageTextInfo> getIcons() {
        return icons;
    }

    public void setIcons(List<ImageTextInfo> icons) {
        this.icons = icons;
    }
}
