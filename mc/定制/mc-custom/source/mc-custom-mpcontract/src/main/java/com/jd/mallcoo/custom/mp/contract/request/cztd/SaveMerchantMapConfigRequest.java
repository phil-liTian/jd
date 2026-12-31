package com.jd.mallcoo.custom.mp.contract.request.cztd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class SaveMerchantMapConfigRequest extends BaseMallIDRequest {

    /*id*/
    @ApiModelProperty(value = "分类ID")
    private long id;

    @ApiModelProperty(value = "A版本名称")
    private String versionNameA;

    @ApiModelProperty(value = "B版本名称")
    private String versionNameB;

    @ApiModelProperty(value = "白图")
    private String imageUrlA;

    @ApiModelProperty(value = "黑图")
    private String imageUrlB;

    @ApiModelProperty(value = "A版本背景图片")
    private String backgroundImageUrlA;

    @ApiModelProperty(value = "B版本背景图片")
    private String backgroundImageUrlB;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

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
