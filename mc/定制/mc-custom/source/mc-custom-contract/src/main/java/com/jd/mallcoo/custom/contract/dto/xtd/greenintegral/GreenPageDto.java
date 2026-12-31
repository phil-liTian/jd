package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ImageTextInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
public class GreenPageDto {
    /**
     * 证书数量
     */
    @ApiModelProperty(value = "轮播图",name = "Banner")
    @JsonProperty("Banner")
    private List<ImageTextInfoDto> banner;
    /**
     * 四个Icon
     */
    @ApiModelProperty(value = "四个Icon",name = "fourIcon")
    @JsonProperty("FourIcon")
    private List<ImageTextInfoDto> fourIcon;
    /**
     * 四个Icon
     */
    @ApiModelProperty(value = "四个Icon",name = "TwoIcon")
    @JsonProperty("TwoIcon")
    private  List<ImageTextInfoDto>  twoIcon;
    /**
     * 上浮标
     */
    @ApiModelProperty(value = "上浮标",name = "UpperBuoy")
    @JsonProperty("UpperBuoy")
    private  ImageTextInfoDto  upperBuoy;
    /**
     * 上浮标
     */
    @ApiModelProperty(value = "下浮标",name = "LowerBuoy")
    @JsonProperty("LowerBuoy")
    private  ImageTextInfoDto lowerBuoy;

    public List<ImageTextInfoDto> getBanner() {
        return banner;
    }

    public void setBanner(List<ImageTextInfoDto> banner) {
        this.banner = banner;
    }

    public List<ImageTextInfoDto> getFourIcon() {
        return fourIcon;
    }

    public void setFourIcon(List<ImageTextInfoDto> fourIcon) {
        this.fourIcon = fourIcon;
    }

    public List<ImageTextInfoDto> getTwoIcon() {
        return twoIcon;
    }

    public void setTwoIcon(List<ImageTextInfoDto> twoIcon) {
        this.twoIcon = twoIcon;
    }

    public ImageTextInfoDto getUpperBuoy() {
        return upperBuoy;
    }

    public void setUpperBuoy(ImageTextInfoDto upperBuoy) {
        this.upperBuoy = upperBuoy;
    }

    public ImageTextInfoDto getLowerBuoy() {
        return lowerBuoy;
    }

    public void setLowerBuoy(ImageTextInfoDto lowerBuoy) {
        this.lowerBuoy = lowerBuoy;
    }
}
