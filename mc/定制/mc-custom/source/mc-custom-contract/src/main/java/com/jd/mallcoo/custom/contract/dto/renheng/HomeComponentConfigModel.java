package com.jd.mallcoo.custom.contract.dto.renheng;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
public class HomeComponentConfigModel {
    /**
     * 组合banner
     */
    @ApiModelProperty(name = "combinedBanners",value = "组合banner")
    private List<CombinedBannerInfoModel> combinedBanners;

    public List<CombinedBannerInfoModel> getCombinedBanners() {
        return combinedBanners;
    }

    public void setCombinedBanners(List<CombinedBannerInfoModel> combinedBanners) {
        this.combinedBanners = combinedBanners;
    }
}
