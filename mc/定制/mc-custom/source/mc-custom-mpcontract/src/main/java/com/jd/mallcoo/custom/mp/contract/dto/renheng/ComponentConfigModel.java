package com.jd.mallcoo.custom.mp.contract.dto.renheng;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
public class ComponentConfigModel extends BaseDto {
    /**
     * 组合banner
     */
    @ApiModelProperty(name = "combinedBanners",value = "组合banner")
    private List<CombinedBannerInfoModel> combinedBanners;
    /**
     * icon
     */
    @ApiModelProperty(name = "icons",value = "Icon")
    private List<ImageTextInfoModel> icons;

    public List<CombinedBannerInfoModel> getCombinedBanners() {
        return combinedBanners;
    }

    public void setCombinedBanners(List<CombinedBannerInfoModel> combinedBanners) {
        this.combinedBanners = combinedBanners;
    }

    public List<ImageTextInfoModel> getIcons() {
        return icons;
    }

    public void setIcons(List<ImageTextInfoModel> icons) {
        this.icons = icons;
    }
}
