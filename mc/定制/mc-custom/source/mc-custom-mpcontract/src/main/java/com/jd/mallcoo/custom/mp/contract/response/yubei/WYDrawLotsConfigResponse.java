package com.jd.mallcoo.custom.mp.contract.response.yubei;

import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class WYDrawLotsConfigResponse {

    @ApiModelProperty(value = "头图")
    private String image;

    @ApiModelProperty(value = "抽签说明")
    private String explain;

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }
}
