package com.jd.paas.custom.api.contract.request.rental;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
public class ShopRentalContentRequest extends BaseMallIdRequest {
    /**
     * 分类id
     */
    @ApiModelProperty(value = "分类id")
    private long configID;

    private BasePageRequest page;
}
