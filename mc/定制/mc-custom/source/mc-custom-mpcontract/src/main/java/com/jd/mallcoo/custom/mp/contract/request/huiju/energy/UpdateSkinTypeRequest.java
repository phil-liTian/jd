package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class UpdateSkinTypeRequest extends BaseMallIDRequest {

    @Min(1)
    @ApiModelProperty(value = "皮肤枚举")
    private Integer energySkinType;

    @ApiModelProperty(value = "种子图片地址")
    private String seedImage;

    @ApiModelProperty(value = "树苗图片地址")
    private String saplingImage;

    @ApiModelProperty(value = "大树图片地址")
    private String treeImage;

    public Integer getEnergySkinType() {
        return energySkinType;
    }

    public void setEnergySkinType(Integer energySkinType) {
        this.energySkinType = energySkinType;
    }

    public String getSeedImage() {
        return seedImage;
    }

    public void setSeedImage(String seedImage) {
        this.seedImage = seedImage;
    }

    public String getSaplingImage() {
        return saplingImage;
    }

    public void setSaplingImage(String saplingImage) {
        this.saplingImage = saplingImage;
    }

    public String getTreeImage() {
        return treeImage;
    }

    public void setTreeImage(String treeImage) {
        this.treeImage = treeImage;
    }
}
