package com.jd.paas.custom.mp.contract.request.rental;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalContentDetailRequest extends BaseMallIdRequest {
    @ApiModelProperty(value = "内容ID")
    private Long contentId;

    public Long getContentId() {
        return contentId;
    }

    public void setContentId(Long contentId) {
        this.contentId = contentId;
    }

}
