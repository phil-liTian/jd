package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class WYDrawLotsConfigRequest extends BaseMallIDRequest {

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
