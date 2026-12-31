package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 更新 报存，推广配置
 */
public class UpdateExtendConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "首页Banner")
    private List<BannerItemModelDto> homeBanners;

    @ApiModelProperty(value = "个人中心Banner")
    private List<BannerItemModelDto> centerBanners;

    @ApiModelProperty(value = "遮罩广告 ADBanner")
    private List<BannerItemModelDto> adBanners;

    public List<BannerItemModelDto> getHomeBanners() {
        return homeBanners;
    }

    public void setHomeBanners(List<BannerItemModelDto> homeBanners) {
        this.homeBanners = homeBanners;
    }

    public List<BannerItemModelDto> getCenterBanners() {
        return centerBanners;
    }

    public void setCenterBanners(List<BannerItemModelDto> centerBanners) {
        this.centerBanners = centerBanners;
    }

    public List<BannerItemModelDto> getAdBanners() {
        return adBanners;
    }

    public void setAdBanners(List<BannerItemModelDto> adBanners) {
        this.adBanners = adBanners;
    }
}
