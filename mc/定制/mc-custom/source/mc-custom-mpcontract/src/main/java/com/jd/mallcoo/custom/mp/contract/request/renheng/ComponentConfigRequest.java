package com.jd.mallcoo.custom.mp.contract.request.renheng;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.renheng.CombinedBannerInfoModel;
import com.jd.mallcoo.custom.mp.contract.dto.renheng.ImageTextInfoModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
public class ComponentConfigRequest extends BaseMallIDRequest {
    /**
     * ID
     */
    @NotNull
    @ApiModelProperty(value = "ID", required = true)
    private Long id;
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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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
