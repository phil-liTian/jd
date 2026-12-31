package com.jd.mallcoo.custom.mp.contract.request.cydyc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalContentDetailRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "内容ID")
    private Long contentId;

    public Long getContentId() {
        return contentId;
    }

    public void setContentId(Long contentId) {
        this.contentId = contentId;
    }

}
