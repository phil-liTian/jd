package com.jd.paas.custom.api.contract.request.rental;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalContentDetailRequest extends BaseMallIdRequest {
    /**
     * 内容
     */
    @ApiModelProperty(value = "内容id")
    private long contentID;

    public long getContentID() {
        return contentID;
    }

    public void setContentID(long contentID) {
        this.contentID = contentID;
    }
}
