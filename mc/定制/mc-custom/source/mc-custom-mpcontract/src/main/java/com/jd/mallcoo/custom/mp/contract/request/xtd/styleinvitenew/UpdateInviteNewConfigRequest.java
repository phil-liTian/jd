package com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.community.ImageTextInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.BubbleInfoDto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-15
 */
public class UpdateInviteNewConfigRequest extends BaseMallIDRequest {
    /**
     *气泡功能位
     */
    @JsonProperty(value = "BubbleList")
    private List<BubbleInfoDto> bubbleList;
    /**
     * 轮播图
     */
    @JsonProperty(value = "BannerList")
    private List<ImageTextInfoDto> bannerList;
    /**
     * 功能按钮
     */
    @JsonProperty(value = "IconList")
    private  List<ImageTextInfoDto> iconList;
    /**
     * 邀新背景图
     */
    @JsonProperty(value = "InviteNewBackground")
    private  String inviteNewBackground;
    /**
     * 商户banner图
     */
    @JsonProperty(value = "ShopBannerList")
    private  List<ImageTextInfoDto> shopBannerList;

    public List<BubbleInfoDto> getBubbleList() {
        return bubbleList;
    }

    public void setBubbleList(List<BubbleInfoDto> bubbleList) {
        this.bubbleList = bubbleList;
    }

    public List<ImageTextInfoDto> getBannerList() {
        return bannerList;
    }

    public void setBannerList(List<ImageTextInfoDto> bannerList) {
        this.bannerList = bannerList;
    }

    public List<ImageTextInfoDto> getIconList() {
        return iconList;
    }

    public void setIconList(List<ImageTextInfoDto> iconList) {
        this.iconList = iconList;
    }

    public String getInviteNewBackground() {
        return inviteNewBackground;
    }

    public void setInviteNewBackground(String inviteNewBackground) {
        this.inviteNewBackground = inviteNewBackground;
    }

    public List<ImageTextInfoDto> getShopBannerList() {
        return shopBannerList;
    }

    public void setShopBannerList(List<ImageTextInfoDto> shopBannerList) {
        this.shopBannerList = shopBannerList;
    }
}
