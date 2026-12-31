package com.jd.mallcoo.custom.mp.contract.response.cztd;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

public class GetMerchantMapConfigResponse extends BaseDto {

    @ApiModelProperty("A版本名称")
    private String versionNameA;
    
    @ApiModelProperty("B版本名称")
    private String versionNameB;

    @ApiModelProperty("白图")
    private String imageUrlA;
    
    @ApiModelProperty("黑图")
    private String imageUrlB;
    
    @ApiModelProperty("A版本背景图片")
    private String backgroundImageUrlA;
    
    @ApiModelProperty("B版本背景图片")
    private String backgroundImageUrlB;

    public String getVersionNameA() {
        return versionNameA;
    }

    public void setVersionNameA(String versionNameA) {
        this.versionNameA = versionNameA;
    }

    public String getVersionNameB() {
        return versionNameB;
    }

    public void setVersionNameB(String versionNameB) {
        this.versionNameB = versionNameB;
    }

    public String getImageUrlA() {
        return imageUrlA;
    }

    public void setImageUrlA(String imageUrlA) {
        this.imageUrlA = imageUrlA;
    }

    public String getImageUrlB() {
        return imageUrlB;
    }

    public void setImageUrlB(String imageUrlB) {
        this.imageUrlB = imageUrlB;
    }
    
    public String getBackgroundImageUrlA() {
        return backgroundImageUrlA;
    }

    public void setBackgroundImageUrlA(String backgroundImageUrlA) {
        this.backgroundImageUrlA = backgroundImageUrlA;
    }

    public String getBackgroundImageUrlB() {
        return backgroundImageUrlB;
    }

    public void setBackgroundImageUrlB(String backgroundImageUrlB) {
        this.backgroundImageUrlB = backgroundImageUrlB;
    }
}
