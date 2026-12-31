package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * Banner
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class BannerDto {
    /**
     * banner的高度
     */
    @JsonProperty("BannerHeight")
    @ApiModelProperty(name = "BannerHeight", value = "banner的高度")
    private long bannerHeight;

    /**
     * banner的内容
     */
    @JsonProperty("Banners")
    @ApiModelProperty(name = "Banners", value = "banner的内容")
    private List<BannerItem> banners;

    public List<BannerItem> getBanners() {
        return banners;
    }

    public void setBanners(List<BannerItem> banners) {
        this.banners = banners;
    }

    public long getBannerHeight() {
        return bannerHeight;
    }

    public void setBannerHeight(long bannerHeight) {
        this.bannerHeight = bannerHeight;
    }

    public static  class  BannerItem {
        /**
         * url
         */
        @JsonProperty("Url")
        @ApiModelProperty(name = "Url", value = "Url")
        private String url;
        /**
         * 标题
         */
        @JsonProperty("Title")
        @ApiModelProperty(name = "Title", value = "标题")
        private String title;
        /**
         * 图片
         */
        @JsonProperty("Picture")
        @ApiModelProperty(name = "Picture", value = "图片")
        private String picture;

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

        public String getPicture() {
            return picture;
        }

        public void setPicture(String picture) {
            this.picture = picture;
        }
    }
}
