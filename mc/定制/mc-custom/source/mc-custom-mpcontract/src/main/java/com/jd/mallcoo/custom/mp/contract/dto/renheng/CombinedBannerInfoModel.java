package com.jd.mallcoo.custom.mp.contract.dto.renheng;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
public class CombinedBannerInfoModel {
    /**
     * 组合名称
     */
    @ApiModelProperty(name = "name",value = "组合名称")
    private String name;
    /**
     * banners
     */
    @ApiModelProperty(name = "banners",value = "轮播图")
    private List<ImageTextInfoModel> banners;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<ImageTextInfoModel> getBanners() {
        return banners;
    }

    public void setBanners(List<ImageTextInfoModel> banners) {
        this.banners = banners;
    }
}

