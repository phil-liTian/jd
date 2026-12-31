package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ImageTextInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-15
 */
@Document(collection = "XTDInviteNewConfig")
public class InviteNewConfig extends BaseMallIdEntity {
    /**
     *气泡功能位
     */
    @Field(value = "BubbleList")
    private List<BubbleInfo> bubbleList;
    /**
     * 轮播图
     */
    @Field(value = "BannerList")
    private List<ImageTextInfo> bannerList;
    /**
     * 功能按钮
     */
    @Field(value = "IconList")
    private  List<ImageTextInfo> iconList;
    /**
     * 邀新背景图
     */
    @Field(value = "InviteNewBackground")
    private  String inviteNewBackground;
    /**
     * 商户banner图
     */
    @Field(value = "ShopBannerList")
    private  List<ImageTextInfo> shopBannerList;

    public List<BubbleInfo> getBubbleList() {
        return bubbleList;
    }

    public void setBubbleList(List<BubbleInfo> bubbleList) {
        this.bubbleList = bubbleList;
    }

    public List<ImageTextInfo> getBannerList() {
        return bannerList;
    }

    public void setBannerList(List<ImageTextInfo> bannerList) {
        this.bannerList = bannerList;
    }

    public List<ImageTextInfo> getIconList() {
        return iconList;
    }

    public void setIconList(List<ImageTextInfo> iconList) {
        this.iconList = iconList;
    }

    public String getInviteNewBackground() {
        return inviteNewBackground;
    }

    public void setInviteNewBackground(String inviteNewBackground) {
        this.inviteNewBackground = inviteNewBackground;
    }

    public List<ImageTextInfo> getShopBannerList() {
        return shopBannerList;
    }

    public void setShopBannerList(List<ImageTextInfo> shopBannerList) {
        this.shopBannerList = shopBannerList;
    }
}
